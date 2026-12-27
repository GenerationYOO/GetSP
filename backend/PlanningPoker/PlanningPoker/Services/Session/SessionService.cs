using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlanningPoker.Contracts.Auth;
using PlanningPoker.Contracts.Sessions;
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
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
            throw new NotFoundException("Сессия не найдена");

        var isOwner = session.OwnerId == userId;
        var isGuestCreator = session.Participants.Any(p =>
            p.Id == userId && p.Role == ParticipantRole.Creator);

        if (!isOwner && !isGuestCreator)
            throw new ForbiddenException("Только создатель может начать оценку");

        if (session.Status != SessionStatus.Lobby)
            throw new ConflictException("Сессия уже начата или завершена");

        session.Status = SessionStatus.InProgress;
        session.StartedAt = DateTime.UtcNow;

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
}