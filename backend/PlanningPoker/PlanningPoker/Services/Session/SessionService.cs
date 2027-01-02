using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlanningPoker.Contracts.Auth;
using PlanningPoker.Contracts.Sessions;
using PlanningPoker.Contracts.Voting;
using PlanningPoker.Data;
using PlanningPoker.Exceptions;
using PlanningPoker.Hubs;
using PlanningPoker.Models;
using PlanningPoker.Services.Auth;
using PlanningPoker.Services.Generate;
using QRCoder;

namespace PlanningPoker.Services.Session;

public class SessionService : ISessionService
{
    private readonly IConfiguration configuration;
    private readonly IMemoryCache cache;
    private readonly AppDbContext db;
    private readonly CodeGeneratorService codeGenerator;
    private readonly IJwtTokenGenerator jwtGenerator;
    private readonly IHubContext<LobbyHub> hubContext;

    public SessionService(AppDbContext db, IMemoryCache cache,
        CodeGeneratorService codeGenerator, IConfiguration configuration,
        IJwtTokenGenerator jwtGenerator, IHubContext<LobbyHub> hubContext)
    {
        this.db = db;
        this.cache = cache;
        this.codeGenerator = codeGenerator;
        this.configuration = configuration;
        this.jwtGenerator = jwtGenerator;
        this.hubContext = hubContext;
    }

    public async Task<SessionDto> GetSessionByCodeAsync(string inviteCode)
    {
        var session = await db.Sessions
            .Include(s => s.Owner)
            .Include(s => s.Participants)
                .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(s => s.InviteCode == inviteCode);

        if (session == null)
            throw new NotFoundException("Сессия с таким кодом не найдена");

        var ownerName = session.Owner?.Username
            ?? session.Participants.FirstOrDefault(p => p.Role == ParticipantRole.Creator)?.GuestName
            ?? "Гость";

        return new SessionDto
        {
            Id = session.Id,
            Name = session.Name,
            OwnerName = ownerName,
            Status = session.Status.ToString(),
            ParticipantCount = session.Participants.Count,
            Participants = session.Participants.Select(MapParticipant).ToList()
        };
    }

    public async Task<CreateSessionResponse> CreateSessionAsync(CreateSessionRequest request, Guid userId)
    {
        var tasks = await GetTasksFromRequestAsync(request.Tasks, request.ImportId);
        var inviteCode = await GenerateUniqueInviteCodeAsync();

        using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var session = new Models.Session
            {
                Name = request.Name,
                InviteCode = inviteCode,
                OwnerId = userId,
                Status = Models.SessionStatus.Lobby,
                CreatedAt = DateTime.UtcNow,
                DeckType = request.DeckType,
                Tasks = BuildSessionTasks(tasks),
                Participants = new List<Models.SessionParticipant>
                {
                    new Models.SessionParticipant
                    {
                        UserId = userId,
                        Role = ParticipantRole.Creator,
                        ConnectionStatus = ConnectionStatus.Connected,
                        JoinedAt = DateTime.UtcNow
                    }
                }
            };

            db.Sessions.Add(session);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            var (inviteLink, base64) = GenerateInviteLinkAndQr(session.InviteCode);

            return new CreateSessionResponse
            {
                SessionId = session.Id,
                Name = session.Name,
                InviteCode = session.InviteCode,
                InviteLink = inviteLink,
                QrCodeBase64 = base64
            };
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<JoinSessionResponse> JoinAsGuestAsync(string inviteCode, JoinSessionRequest request, Guid? userId = null, Guid? participantIdFromToken = null)
    {
        if (!AvatarPalette.IsValid(request.AvatarColor))
            throw new ValidationException("Недопустимый цвет аватарки.");

        var session = await db.Sessions
            .Include(s => s.Participants)
                .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(s => s.InviteCode == inviteCode);

        if (session == null)
            throw new NotFoundException("Сессия с таким кодом не найдена");

        SessionParticipant? existingCreator = null;

        if (userId != null)
            existingCreator = session.Participants
                .FirstOrDefault(p => p.UserId == userId && p.Role == ParticipantRole.Creator);

        if (existingCreator == null && participantIdFromToken != null)
            existingCreator = session.Participants
                .FirstOrDefault(p => p.Id == participantIdFromToken && p.Role == ParticipantRole.Creator);

        if (existingCreator != null)
        {
            string creatorToken;

            if (existingCreator.UserId != null)
            {
                var user = existingCreator.User ?? await db.Users.FindAsync(existingCreator.UserId);
                if (user == null)
                    throw new NotFoundException("Пользователь не найден");
                creatorToken = jwtGenerator.GenerateToken(user);
            }
            else
            {
                creatorToken = jwtGenerator.GenerateTokenForGuest(existingCreator);
            }

            return new JoinSessionResponse
            {
                ParticipantId = existingCreator.Id,
                GuestName = existingCreator.GuestName ?? existingCreator.User?.Username ?? "Создатель",
                AvatarColor = existingCreator.AvatarColor ?? existingCreator.User?.AvatarColor ?? "#1E7656",
                SessionId = session.Id,
                AccessToken = creatorToken
            };
        }

        if (session.Participants.Count(p => p.ConnectionStatus != ConnectionStatus.Left) >= 50)
            throw new ValidationException("Достигнут лимит участников (50)");

        var participant = new Models.SessionParticipant
        {
            SessionId = session.Id,
            GuestName = request.GuestName,
            AvatarColor = request.AvatarColor.ToUpperInvariant(),
            Role = ParticipantRole.Participant,
            JoinedAt = DateTime.UtcNow
        };

        db.SessionParticipants.Add(participant);
        await db.SaveChangesAsync();

        await hubContext.Clients.Group(session.Id.ToString())
            .SendAsync("ParticipantJoined", new
            {
                id = participant.Id,
                name = participant.GuestName,
                avatarColor = participant.AvatarColor,
                role = participant.Role.ToString(),
                connectionStatus = participant.ConnectionStatus.ToString(),
                joinedAt = participant.JoinedAt
            });

        var token = jwtGenerator.GenerateTokenForGuest(participant);

        return new JoinSessionResponse
        {
            ParticipantId = participant.Id,
            GuestName = participant.GuestName,
            AvatarColor = participant.AvatarColor,
            SessionId = session.Id,
            AccessToken = token
        };
    }

    public async Task<CreateGuestSessionResponse> CreateGuestSessionAsync(CreateGuestSessionRequest request)
    {
        if (!AvatarPalette.IsValid(request.AvatarColor))
            throw new ValidationException("Недопустимый цвет аватарки.");

        var tasks = await GetTasksFromRequestAsync(request.Tasks, request.ImportId);
        var inviteCode = await GenerateUniqueInviteCodeAsync();

        using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var session = new Models.Session
            {
                Name = request.Name,
                InviteCode = inviteCode,
                OwnerId = null,
                Status = Models.SessionStatus.Lobby,
                CreatedAt = DateTime.UtcNow,
                DeckType = request.DeckType,
                Tasks = BuildSessionTasks(tasks),
                Participants = new List<Models.SessionParticipant>
                {
                    new Models.SessionParticipant
                    {
                        UserId = null,
                        GuestName = request.GuestName,
                        AvatarColor = request.AvatarColor.ToUpperInvariant(),
                        Role = ParticipantRole.Creator,
                        ConnectionStatus = ConnectionStatus.Connected,
                        JoinedAt = DateTime.UtcNow
                    }
                }
            };

            db.Sessions.Add(session);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            var ownerParticipant = session.Participants.First();
            var token = jwtGenerator.GenerateTokenForGuest(ownerParticipant);

            var (inviteLink, base64) = GenerateInviteLinkAndQr(session.InviteCode);

            return new CreateGuestSessionResponse
            {
                SessionId = session.Id,
                Name = session.Name,
                InviteCode = session.InviteCode,
                InviteLink = inviteLink,
                QrCodeBase64 = base64,
                ParticipantId = ownerParticipant.Id,
                GuestName = ownerParticipant.GuestName!,
                AvatarColor = ownerParticipant.AvatarColor!,
                AccessToken = token
            };
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<LobbyDto> GetLobbyAsync(Guid sessionId, Guid userId)
    {
        var session = await db.Sessions
            .Include(s => s.Participants)
                .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            throw new NotFoundException("Сессия не найдена");

        var isOwner = session.OwnerId == userId;
        var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

        if (!isOwner && !isParticipant)
            throw new ForbiddenException("Вы не являетесь участником этой сессии");

        var participants = session.Participants
            .Where(p => p.ConnectionStatus != ConnectionStatus.Left)
            .OrderBy(p => p.Role == ParticipantRole.Creator ? 0 : 1)
            .ThenBy(p => p.JoinedAt)
            .Select(p => new LobbyParticipantDto
            {
                Id = p.Id,
                Name = p.User != null ? p.User.Username : (p.GuestName ?? "Гость"),
                AvatarColor = p.User != null ? p.User.AvatarColor : (p.AvatarColor ?? "#1E7656"),
                Role = p.Role.ToString(),
                ConnectionStatus = p.ConnectionStatus.ToString(),
                JoinedAt = p.JoinedAt
            }).ToList();

        var (inviteLink, base64) = GenerateInviteLinkAndQr(session.InviteCode);

        return new LobbyDto
        {
            SessionId = session.Id,
            SessionName = session.Name,
            JoinCode = session.InviteCode,
            Status = session.Status.ToString(),
            ParticipantsCount = participants.Count,
            InviteLink = inviteLink,
            QrCodeBase64 = base64,
            Participants = participants
        };
    }

    private ParticipantDto MapParticipant(Models.SessionParticipant p)
    {
        return new ParticipantDto
        {
            ParticipantId = p.Id,
            Name = p.User != null ? p.User.Username : (p.GuestName ?? "Гость"),
            AvatarColor = p.User != null ? p.User.AvatarColor : (p.AvatarColor ?? "#1E7656"),
            Role = p.Role.ToString(),
            IsGuest = p.UserId == null
        };
    }

    private async Task<List<ImportedTaskDto>> GetTasksFromRequestAsync(List<ImportedTaskDto>? tasks, string? importId)
    {
        if (tasks != null && tasks.Any())
            return tasks;

        if (!string.IsNullOrEmpty(importId))
        {
            var importTasks = cache.Get<List<ImportedTaskDto>>(importId);
            if (importTasks == null || !importTasks.Any())
                throw new ValidationException("Задачи не найдены или срок их действия истек.");
            return importTasks;
        }

        throw new ValidationException("Задачи не переданы.");
    }

    private async Task<string> GenerateUniqueInviteCodeAsync()
    {
        var attempts = 0;
        const int maxAttempts = 10;

        while (true)
        {
            var inviteCode = codeGenerator.GenerateInviteCode();
            attempts++;

            if (attempts > maxAttempts)
                throw new Exception("Не удалось сгенерировать уникальный код приглашения.");

            if (!await db.Sessions.AnyAsync(s => s.InviteCode == inviteCode))
                return inviteCode;
        }
    }

    private List<Models.SessionTask> BuildSessionTasks(List<ImportedTaskDto> tasks)
    {
        return tasks.Select(t => new Models.SessionTask
        {
            ExternalId = t.ExternalId,
            Title = t.Title,
            Description = t.Description,
            Project = t.Project,
            Tags = t.Tags != null ? string.Join(",", t.Tags) : null,
            Priority = t.Priority,
            Reporter = t.Reporter,
            Type = t.Type,
            State = t.State,
            Assignee = t.Assignee,
            OriginalEstimation = t.OriginalEstimation,
            StoryPoints = t.StoryPoints,
            Sprints = t.Sprints,
            IdealDays = t.IdealDays,
            Votes = t.Votes,
            CreatedAtSource = t.CreatedAtSource,
            UpdatedAtSource = t.UpdatedAtSource,
            IsCompleted = t.IsCompleted,
            Order = t.Order
        }).ToList();
    }

    private (string InviteLink, string QrCodeBase64) GenerateInviteLinkAndQr(string inviteCode)
    {
        var frontendUrl = configuration["FrontendUrl"] ?? "http://localhost:5173";
        var inviteLink = $"{frontendUrl}/join/{inviteCode}";

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(inviteLink, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        var qrCodeBytes = qrCode.GetGraphic(
            pixelsPerModule: 20,
            darkColorRgba: new byte[] { 0, 0, 0, 255 },
            lightColorRgba: new byte[] { 255, 255, 255, 0 },
            drawQuietZones: false
        );
        var base64 = Convert.ToBase64String(qrCodeBytes);

        return (inviteLink, base64);
    }

    public async Task<JoinSessionUserResponse> JoinAsUserAsync(string inviteCode, Guid userId)
    {
        var session = await db.Sessions
            .Include(s => s.Participants) 
            .FirstOrDefaultAsync(s => s.InviteCode == inviteCode);

        if (session == null)
            throw new NotFoundException("Сессия с таким кодом не найдена");

        if (session.Participants.Count(p => p.ConnectionStatus != ConnectionStatus.Left) >= 50)
            throw new ValidationException("Достигнут лимит участников (50)");

        var user = await db.Users.FindAsync(userId);
        if (user == null)
            throw new NotFoundException("Пользователь не найден");

        var existingParticipant = session.Participants
            .FirstOrDefault(p => p.UserId == userId);

        if (existingParticipant != null)
        {
            var dto = MapParticipant(existingParticipant);
            return new JoinSessionUserResponse
            {
                ParticipantId = dto.ParticipantId,
                SessionId = session.Id,
                Username = dto.Name,       
                AvatarColor = dto.AvatarColor,
                Role = dto.Role
            };
        }

        var participant = new Models.SessionParticipant
        {
            SessionId = session.Id,
            UserId = userId,
            Role = ParticipantRole.Participant,
            JoinedAt = DateTime.UtcNow
        };

        db.SessionParticipants.Add(participant);
        await db.SaveChangesAsync();
        await hubContext.Clients.Group(session.Id.ToString())
            .SendAsync("ParticipantJoined", new
            {
                id = participant.Id,
                name = user.Username,
                avatarColor = user.AvatarColor,
                role = participant.Role.ToString(),
                connectionStatus = participant.ConnectionStatus.ToString(),
                joinedAt = participant.JoinedAt
            });

        return new JoinSessionUserResponse
        {
            ParticipantId = participant.Id,
            SessionId = session.Id,
            Username = user.Username,
            AvatarColor = user.AvatarColor,
            Role = participant.Role.ToString()
        };
    }
    public async Task StartSessionAsync(Guid sessionId, Guid userId)
    {
        var session = await db.Sessions
            .Include(s => s.Participants)
            .Include(s => s.Tasks)
            .Include(s => s.Rounds)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            throw new NotFoundException("Сессия не найдена");

        var isOwner = session.OwnerId == userId;
        var isGuestCreator = session.Participants.Any(p =>
            p.Id == userId && p.Role == ParticipantRole.Creator);

        if (!isOwner && !isGuestCreator)
            throw new ForbiddenException("Только создатель может начать оценку");

        if (session.Status != SessionStatus.Lobby)
            throw new ConflictException("Сессия уже начата или завершена", ErrorCode.SessionAlreadyStarted);

        var firstTask = session.Tasks.OrderBy(t => t.Order).FirstOrDefault();
        if (firstTask == null)
            throw new ValidationException("В сессии нет задач для оценки");

        session.Status = SessionStatus.InProgress;
        session.StartedAt = DateTime.UtcNow;
        session.CurrentTaskId = firstTask.Id;

        var round = new VotingRound
        {
            TaskId = firstTask.Id,
            SessionId = session.Id,
            RoundNumber = 1,
            Status = RoundStatus.Voting,
            StartedAt = DateTime.UtcNow
        };
        db.VotingRounds.Add(round);

        await db.SaveChangesAsync();

        await hubContext.Clients.Group(sessionId.ToString())
            .SendAsync("SessionStarted", new
            {
                sessionId = session.Id,
                status = session.Status.ToString(),
                startedAt = session.StartedAt
            });
    }

    public async Task<List<LobbyTaskDto>> GetSessionTasksAsync(Guid sessionId, Guid userId)
    {
        var session = await db.Sessions
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            throw new NotFoundException("Сессия не найдена");

        var isOwner = session.OwnerId == userId;
        var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

        if (!isOwner && !isParticipant)
            throw new ForbiddenException("Вы не являетесь участником этой сессии");

        var tasks = await db.SessionTasks
            .Where(t => t.SessionId == sessionId)
            .OrderBy(t => t.Order)
            .Select(t => new LobbyTaskDto
            {
                Id = t.Id,
                ExternalId = t.ExternalId,
                Title = t.Title,
                Description = t.Description,
                Priority = t.Priority.ToString(),
                Tags = t.Tags,
                Reporter = t.Reporter,
                Assignee = t.Assignee,
                CreatedAtSource = t.CreatedAtSource,
                UpdatedAtSource = t.UpdatedAtSource
            })
            .ToListAsync();

        return tasks;
    }

    public async Task RemoveParticipantAsync(Guid sessionId, Guid participantId, Guid requesterId)
    {
        var session = await db.Sessions
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            throw new NotFoundException("Сессия не найдена");

        var requester = session.Participants.FirstOrDefault(p => p.Id == requesterId || p.UserId == requesterId);
        if (requester == null || requester.Role != ParticipantRole.Creator)
            throw new ForbiddenException("Только создатель может удалять участников");

        var participantToRemove = session.Participants.FirstOrDefault(p => p.Id == participantId);
        if (participantToRemove == null)
            throw new NotFoundException("Участник не найден");

        if (participantToRemove.Id == requester.Id)
            throw new ForbiddenException("Создатель не может удалить самого себя");

        participantToRemove.ConnectionStatus = ConnectionStatus.Left;
        participantToRemove.LeftAt = DateTime.UtcNow;
        participantToRemove.RemovalReason = RemovalReason.RemovedByCreator;

        await db.SaveChangesAsync();
        await hubContext.Clients.Group(sessionId.ToString())
            .SendAsync("ParticipantRemoved", new
            {
                participantId = participantToRemove.Id,
                connectionStatus = participantToRemove.ConnectionStatus.ToString()
            });
    }

    public async Task LeaveSessionAsync(Guid sessionId, Guid participantId)
    {
        var session = await db.Sessions
            .Include(s => s.Participants)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            throw new NotFoundException("Сессия не найдена");

        var participant = session.Participants.FirstOrDefault(p => p.Id == participantId || p.UserId == participantId);
        if (participant == null)
            throw new NotFoundException("Вы не являетесь участником этой сессии");

        if (participant.Role == ParticipantRole.Creator)
            throw new ForbiddenException("Создатель не может покинуть лобби");

        participant.ConnectionStatus = ConnectionStatus.Left;
        participant.LeftAt = DateTime.UtcNow;
        participant.RemovalReason = RemovalReason.Voluntary;

        await db.SaveChangesAsync();
        await hubContext.Clients.Group(sessionId.ToString())
            .SendAsync("ParticipantLeft", new
            {
                participantId = participant.Id,
                connectionStatus = participant.ConnectionStatus.ToString()
            });
    }

    public async Task<VotingStateDto> GetVotingStateAsync(Guid sessionId, Guid userId)
    {
        var session = await db.Sessions
            .Include(s => s.Participants)
                .ThenInclude(p => p.User)
            .Include(s => s.CurrentTask)
            .Include(s => s.Tasks)
            .Include(s => s.Rounds)
                .ThenInclude(r => r.Votes)
            .Include(s => s.Rounds)
                .ThenInclude(r => r.Statistics)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            throw new NotFoundException("Сессия не найдена");

        var isOwner = session.OwnerId == userId;
        var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

        if (!isOwner && !isParticipant)
            throw new ForbiddenException("Вы не являетесь участником этой сессии");

        var currentRound = session.CurrentTaskId == null
            ? null
            : session.Rounds
                .Where(r => r.TaskId == session.CurrentTaskId)
                .OrderByDescending(r => r.RoundNumber)
                .FirstOrDefault(r => r.Status != RoundStatus.Completed);

        var isRevealed = currentRound != null &&
                         (currentRound.Status == RoundStatus.Revealed || currentRound.Status == RoundStatus.Completed);

        var votes = currentRound?.Votes.ToList() ?? new List<Vote>();

        var currentParticipant = session.Participants
            .FirstOrDefault(p => p.Id == userId || p.UserId == userId);

        var currentRole = currentParticipant?.Role.ToString() ?? "Creator";

        var upcomingTasks = session.Tasks
            .Where(t => t.Order > (session.CurrentTask?.Order ?? 0))
            .OrderBy(t => t.Order)
            .Take(3)
            .Select(t => MapToCurrentTaskDto(t))
            .ToList();

        var currentTaskNumber = session.CurrentTask != null
            ? session.Tasks.OrderBy(t => t.Order).ToList().IndexOf(session.CurrentTask) + 1
            : 0;

        var totalTasksCount = session.Tasks.Count;

        var participants = session.Participants
            .Where(p => p.ConnectionStatus != ConnectionStatus.Left)
            .OrderBy(p => p.Role == ParticipantRole.Creator ? 0 : 1)
            .ThenBy(p => p.JoinedAt)
            .Select(p =>
            {
                var vote = votes.FirstOrDefault(v => v.ParticipantId == p.Id);
                var isSelf = p.Id == currentParticipant?.Id;

                VoteValueDto? answer = null;
                if (isRevealed || isSelf)
                {
                    if (vote != null)
                        answer = new VoteValueDto
                        {
                            Value = vote.Value,
                            SpecialValue = vote.SpecialValue?.ToString(),
                            StringValue = vote.StringValue             
                        };
                }

                return new VotingParticipantDto
                {
                    Id = p.Id,
                    Name = p.User != null ? p.User.Username : (p.GuestName ?? "Гость"),
                    AvatarColor = p.User != null ? p.User.AvatarColor : (p.AvatarColor ?? "#1E7656"),
                    Role = p.Role.ToString(),
                    HasAnswered = vote != null,
                    ConnectionStatus = p.ConnectionStatus.ToString(),
                    Answer = answer
                };
            }).ToList();

        var myVoteEntity = currentParticipant != null
            ? votes.FirstOrDefault(v => v.ParticipantId == currentParticipant.Id)
            : null;

        var myVote = myVoteEntity != null
            ? new VoteValueDto
            {
                Value = myVoteEntity.Value,
                SpecialValue = myVoteEntity.SpecialValue?.ToString(),
                StringValue = myVoteEntity.StringValue
            }
            : null;

        RoundStatisticsDto? statistics = null;
        if (isRevealed && currentRound != null)
        {
            var stat = currentRound.Statistics.OrderByDescending(s => s.CalculatedAt).FirstOrDefault();
            if (stat != null)
            {
                statistics = new RoundStatisticsDto
                {
                    Mode = string.IsNullOrEmpty(stat.Mode)
                        ? new List<decimal>()
                        : System.Text.Json.JsonSerializer.Deserialize<List<decimal>>(stat.Mode) ?? new List<decimal>(),
                    Median = stat.Median,
                    Average = stat.Average,
                    MinValue = stat.MinValue,
                    MaxValue = stat.MaxValue,
                    Range = stat.Range,
                    NumericVotesCount = stat.NumericVotesCount,
                    CannotEstimateCount = stat.CannotEstimateCount,
                    NeedBreakCount = stat.NeedBreakCount,
                    NoAnswerCount = stat.NoAnswerCount,
                    Distribution = string.IsNullOrEmpty(stat.Distribution)
                        ? new List<DistributionItemDto>()
                        : System.Text.Json.JsonSerializer
                        .Deserialize<List<DistributionItemDto>>(stat.Distribution) 
                        ?? new List<DistributionItemDto>()
                };
            }
        }

        return new VotingStateDto
        {
            SessionId = session.Id,
            CurrentTask = session.CurrentTask == null ? null : MapToCurrentTaskDto(session.CurrentTask),
            Participants = participants,
            Round = currentRound == null ? null : new RoundDto
            {
                Id = currentRound.Id,
                RoundNumber = currentRound.RoundNumber,
                Status = currentRound.Status.ToString()
            },
            AnsweredCount = votes.Count,
            ParticipantsCount = participants.Count,
            MyVote = myVote,
            Statistics = statistics,
            UpcomingTasks = upcomingTasks,
            MyRole = currentRole,
            TotalTasksCount = totalTasksCount,
            CurrentTaskNumber = currentTaskNumber,
            DeckType = session.DeckType.ToString()
        };
    }

    public async Task<VoteResponseDto> SubmitVoteAsync(Guid roundId, Guid userId, SubmitVoteRequest request)
    {
        var round = await db.VotingRounds
            .Include(r => r.Session)
                .ThenInclude(s => s.Participants)
            .Include(r => r.Votes)
            .FirstOrDefaultAsync(r => r.Id == roundId);

        if (round == null)
            throw new NotFoundException("Раунд не найден");

        if (round.Status != RoundStatus.Voting)
            throw new ConflictException("Голосование уже завершено или карточки раскрыты", ErrorCode.RoundNotRevealed);

        var participant = round.Session.Participants
            .FirstOrDefault(p => p.Id == userId || p.UserId == userId);

        if (participant == null)
            throw new ForbiddenException("Вы не являетесь участником этой сессии");

        var specified = (request.Value.HasValue ? 1 : 0)
                      + (!string.IsNullOrEmpty(request.SpecialValue) ? 1 : 0)
                      + (!string.IsNullOrEmpty(request.StringValue) ? 1 : 0);

        if (specified != 1)
            throw new ValidationException("Нужно указать ровно одно из: value, specialValue или stringValue");

        decimal? value = null;
        SpecialValue? special = null;
        string? stringValue = null;

        var deckType = round.Session.DeckType;

        if (request.Value.HasValue)
        {
            if (!CardDecks.IsValidNumeric(deckType, request.Value))
                throw new ValidationException("Недопустимое числовое значение карточки для выбранного набора");
            value = request.Value.Value;
        }
        else if (!string.IsNullOrEmpty(request.SpecialValue))
        {
            if (!Enum.TryParse<SpecialValue>(request.SpecialValue, true, out var parsed))
                throw new ValidationException("Недопустимое специальное значение");
            special = parsed;
        }
        else if (!string.IsNullOrEmpty(request.StringValue))
        {
            if (!CardDecks.IsValidString(deckType, request.StringValue))
                throw new ValidationException("Недопустимое строковое значение карточки для выбранного набора");
            stringValue = request.StringValue;
        }

        var existingVote = round.Votes.FirstOrDefault(v => v.ParticipantId == participant.Id);
        bool isUpdate = existingVote != null;

        if (existingVote != null)
        {
            bool isChanged = existingVote.Value != value
                          || existingVote.SpecialValue != special
                          || existingVote.StringValue != stringValue;

            if (isChanged)
            {
                db.VoteHistories.Add(new VoteHistory
                {
                    RoundId = round.Id,
                    ParticipantId = participant.Id,
                    OldValue = existingVote.Value,
                    OldSpecialValue = existingVote.SpecialValue,
                    OldStringValue = existingVote.StringValue,
                    NewValue = value,
                    NewSpecialValue = special,
                    NewStringValue = stringValue,
                    ChangedAt = DateTime.UtcNow
                });
            }

            existingVote.Value = value;
            existingVote.SpecialValue = special;
            existingVote.StringValue = stringValue;
            existingVote.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            existingVote = new Vote
            {
                RoundId = round.Id,
                ParticipantId = participant.Id,
                Value = value,
                SpecialValue = special,
                StringValue = stringValue,
                SubmittedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            db.Votes.Add(existingVote);
        }

        await db.SaveChangesAsync();

        var answeredCount = await db.Votes.CountAsync(v => v.RoundId == roundId);
        var participantsCount = round.Session.Participants.Count(p => p.ConnectionStatus != ConnectionStatus.Left);

        var eventName = isUpdate ? "VoteUpdated" : "VoteSubmitted";
        await hubContext.Clients.Group(round.SessionId.ToString())
            .SendAsync(eventName, new
            {
                roundId = round.Id,
                participantId = participant.Id,
                answeredCount = answeredCount,
                participantsCount = participantsCount,
                hasAnswered = true
            });

        return new VoteResponseDto
        {
            VoteId = existingVote.Id,
            RoundId = existingVote.RoundId,
            ParticipantId = existingVote.ParticipantId,
            Value = existingVote.Value,
            SpecialValue = existingVote.SpecialValue?.ToString(),
            StringValue = existingVote.StringValue,
            SubmittedAt = existingVote.SubmittedAt,
            UpdatedAt = existingVote.UpdatedAt
        };
    }

    public async Task NextTaskAsync(Guid sessionId, Guid userId, decimal? finalStoryPoints)
    {
        var session = await db.Sessions
            .Include(s => s.Participants)
            .Include(s => s.Tasks)
            .Include(s => s.Rounds)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            throw new NotFoundException("Сессия не найдена");

        var isOwner = session.OwnerId == userId;
        var isGuestCreator = session.Participants.Any(p => p.Id == userId && p.Role == ParticipantRole.Creator);

        if (!isOwner && !isGuestCreator)
            throw new ForbiddenException("Только создатель может перейти к следующей задаче");

        if (session.CurrentTaskId == null)
            throw new ConflictException("Нет активной задачи");

        var currentRound = session.Rounds
            .Where(r => r.TaskId == session.CurrentTaskId)
            .OrderByDescending(r => r.RoundNumber)
            .FirstOrDefault();

        if (currentRound == null || currentRound.Status != RoundStatus.Revealed)
            throw new ConflictException("Сначала нужно раскрыть карточки текущего раунда", ErrorCode.RoundNotRevealed);

        var participantsCount = session.Participants.Count(p => p.ConnectionStatus != ConnectionStatus.Left);
        var answeredCount = await db.Votes.CountAsync(v => v.RoundId == currentRound.Id);
        if (answeredCount < participantsCount)
            throw new ConflictException("Не все участники отправили ответы", ErrorCode.Conflict);

        if (finalStoryPoints.HasValue && !CardDecks.IsValidNumeric(session.DeckType, finalStoryPoints))
            throw new ValidationException("Итоговая оценка не соответствует выбранной колоде");

        if (finalStoryPoints.HasValue)
        {
            var estimate = new TaskFinalEstimate
            {
                TaskId = session.CurrentTaskId.Value,
                FinalStoryPoints = finalStoryPoints.Value,
                RoundId = currentRound.Id,
                FixedAt = DateTime.UtcNow
            };
            db.TaskFinalEstimates.Add(estimate);

            var currentTask = await db.SessionTasks.FindAsync(session.CurrentTaskId.Value);
            if (currentTask != null)
                currentTask.FinalStoryPoints = finalStoryPoints.Value;
        }

        currentRound.Status = RoundStatus.Completed;
        currentRound.CompletedAt = DateTime.UtcNow;

        var currentTaskEntity = session.Tasks.FirstOrDefault(t => t.Id == session.CurrentTaskId);
        var nextTask = session.Tasks
            .Where(t => t.Order > (currentTaskEntity?.Order ?? 0))
            .OrderBy(t => t.Order)
            .FirstOrDefault();

        if (nextTask == null)
        {
            session.Status = SessionStatus.Finished;
            session.CurrentTaskId = null;

            await db.SaveChangesAsync();

            await hubContext.Clients.Group(sessionId.ToString())
                .SendAsync("SessionFinished", new { sessionId = session.Id });

            return;
        }

        session.CurrentTaskId = nextTask.Id;

        var newRound = new VotingRound
        {
            TaskId = nextTask.Id,
            SessionId = session.Id,
            RoundNumber = 1,
            Status = RoundStatus.Voting,
            StartedAt = DateTime.UtcNow
        };
        db.VotingRounds.Add(newRound);

        await db.SaveChangesAsync();

        await hubContext.Clients.Group(sessionId.ToString())
            .SendAsync("CurrentTaskChanged", new
            {
                taskId = nextTask.Id,
                externalId = nextTask.ExternalId,
                title = nextTask.Title,
                description = nextTask.Description,
                roundId = newRound.Id,
                roundNumber = newRound.RoundNumber
            });
    }

    private CurrentTaskDto MapToCurrentTaskDto(SessionTask task)
    {
        return new CurrentTaskDto
        {
            Id = task.Id,
            ExternalId = task.ExternalId,
            Title = task.Title,
            Description = task.Description,
            Priority = (int)task.Priority,
            Tags = string.IsNullOrEmpty(task.Tags)
                ? new List<string>()
                : task.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.Trim())
                    .ToList(),
            Reporter = task.Reporter,
            Assignee = task.Assignee,
            CreatedAtSource = task.CreatedAtSource,
            UpdatedAtSource = task.UpdatedAtSource
        };
    }

    public async Task RevealRoundAsync(Guid roundId, Guid userId)
    {
        var round = await db.VotingRounds
            .Include(r => r.Session)
                .ThenInclude(s => s.Participants)
            .Include(r => r.Votes)
            .FirstOrDefaultAsync(r => r.Id == roundId);

        if (round == null)
            throw new NotFoundException("Раунд не найден");

        var session = round.Session;

        var isOwner = session.OwnerId == userId;
        var isGuestCreator = session.Participants.Any(p =>
            p.Id == userId && p.Role == ParticipantRole.Creator);

        if (!isOwner && !isGuestCreator)
            throw new ForbiddenException("Только создатель может открыть карточки");

        if (round.Status != RoundStatus.Voting)
            throw new ConflictException("Раунд не в статусе Voting", ErrorCode.RoundNotRevealed);

        if (!round.Votes.Any())
            throw new ConflictException("Сначала должен поступить хотя бы один ответ", ErrorCode.RoundNotRevealed);

        var now = DateTime.UtcNow;
        var revealAt = now.AddSeconds(3);

        round.Status = RoundStatus.RevealCountdown;
        round.RevealStartedAt = now;
        round.RevealedAt = revealAt;

        await db.SaveChangesAsync();

        await hubContext.Clients.Group(session.Id.ToString())
            .SendAsync("RevealCountdownStarted", new
            {
                roundId = round.Id,
                countdownSeconds = 3,
                revealAt = revealAt
            });
    }

    public async Task<RoundDto> CreateNewRoundAsync(Guid taskId, Guid userId)
    {
        var task = await db.SessionTasks
            .Include(t => t.Session)
                .ThenInclude(s => s.Participants)
            .Include(t => t.Rounds)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null)
            throw new NotFoundException("Задача не найдена");

        var session = task.Session;

        var isOwner = session.OwnerId == userId;
        var isGuestCreator = session.Participants.Any(p =>
            p.Id == userId && p.Role == ParticipantRole.Creator);

        if (!isOwner && !isGuestCreator)
            throw new ForbiddenException("Только создатель может запустить переголосование");

        var lastRound = task.Rounds.OrderByDescending(r => r.RoundNumber).FirstOrDefault();
        if (lastRound == null ||
            (lastRound.Status != RoundStatus.Revealed && lastRound.Status != RoundStatus.Completed))
            throw new ConflictException("Переголосование доступно только после раскрытия карточек", ErrorCode.RoundNotRevealed);

        var activeRound = task.Rounds.Any(r =>
            r.Status == RoundStatus.Voting || r.Status == RoundStatus.RevealCountdown);
        if (activeRound)
            throw new ConflictException("Для задачи уже есть активный раунд", ErrorCode.Conflict);

        var newRoundNumber = lastRound.RoundNumber + 1;

        var newRound = new VotingRound
        {
            TaskId = task.Id,
            SessionId = session.Id,
            RoundNumber = newRoundNumber,
            Status = RoundStatus.Voting,
            StartedAt = DateTime.UtcNow
        };

        db.VotingRounds.Add(newRound);
        await db.SaveChangesAsync();

        if (session.CurrentTaskId != task.Id)
        {
            session.CurrentTaskId = task.Id;
            await db.SaveChangesAsync();
        }

        await hubContext.Clients.Group(session.Id.ToString())
            .SendAsync("NewRoundStarted", new
            {
                roundId = newRound.Id,
                roundNumber = newRound.RoundNumber,
                status = newRound.Status.ToString(),
                answeredCount = 0,
                participantsCount = session.Participants.Count(p => p.ConnectionStatus != ConnectionStatus.Left)
            });

        return new RoundDto
        {
            Id = newRound.Id,
            RoundNumber = newRound.RoundNumber,
            Status = newRound.Status.ToString()
        };
    }

    public async Task<RoundStatisticsDto> GetStatisticsAsync(Guid roundId, Guid userId)
    {
        var round = await db.VotingRounds
            .Include(r => r.Session)
                .ThenInclude(s => s.Participants)
            .Include(r => r.Statistics)
            .FirstOrDefaultAsync(r => r.Id == roundId);

        if (round == null)
            throw new NotFoundException("Раунд не найден");

        var session = round.Session;

        var isOwner = session.OwnerId == userId;
        var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

        if (!isOwner && !isParticipant)
            throw new ForbiddenException("Вы не являетесь участником этой сессии");

        var isRevealed = round.Status == RoundStatus.Revealed || round.Status == RoundStatus.Completed;
        if (!isRevealed)
            throw new ConflictException("Статистика доступна только после раскрытия карточек", ErrorCode.RoundNotRevealed);

        var stat = round.Statistics.OrderByDescending(s => s.CalculatedAt).FirstOrDefault();
        if (stat == null)
            throw new NotFoundException("Статистика для этого раунда не найдена");

        return new RoundStatisticsDto
        {
            Mode = string.IsNullOrEmpty(stat.Mode)
                ? new List<decimal>()
                : System.Text.Json.JsonSerializer.Deserialize<List<decimal>>(stat.Mode) ?? new List<decimal>(),
            Median = stat.Median,
            Average = stat.Average,
            MinValue = stat.MinValue,
            MaxValue = stat.MaxValue,
            Range = stat.Range,
            NumericVotesCount = stat.NumericVotesCount,
            CannotEstimateCount = stat.CannotEstimateCount,
            NeedBreakCount = stat.NeedBreakCount,
            NoAnswerCount = stat.NoAnswerCount,
            Distribution = string.IsNullOrEmpty(stat.Distribution)
                ? new List<DistributionItemDto>()
                : System.Text.Json.JsonSerializer.Deserialize<List<DistributionItemDto>>(stat.Distribution) ?? new List<DistributionItemDto>()
        };
    }

    public async Task<VotesResponseDto> GetVotesAsync(Guid roundId, Guid userId)
    {
        var round = await db.VotingRounds
            .Include(r => r.Session)
                .ThenInclude(s => s.Participants)
                    .ThenInclude(p => p.User)
            .Include(r => r.Votes)
            .FirstOrDefaultAsync(r => r.Id == roundId);

        if (round == null)
            throw new NotFoundException("Раунд не найден");

        var session = round.Session;

        var isOwner = session.OwnerId == userId;
        var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

        if (!isOwner && !isParticipant)
            throw new ForbiddenException("Вы не являетесь участником этой сессии");

        var isRevealed = round.Status == RoundStatus.Revealed || round.Status == RoundStatus.Completed;

        var votes = session.Participants
            .Where(p => p.ConnectionStatus != ConnectionStatus.Left)
            .Select(p =>
            {
                var vote = round.Votes.FirstOrDefault(v => v.ParticipantId == p.Id);

                return new VoteItemDto
                {
                    ParticipantId = p.Id,
                    ParticipantName = p.User != null ? p.User.Username : (p.GuestName ?? "Гость"),
                    HasAnswered = vote != null,
                    Value = isRevealed ? vote?.Value : null,
                    SpecialValue = isRevealed ? vote?.SpecialValue?.ToString() : null,
                    StringValue = isRevealed ? vote?.StringValue : null
                };
            }).ToList();

        return new VotesResponseDto
        {
            RoundId = round.Id,
            IsRevealed = isRevealed,
            Votes = votes
        };
    }
}