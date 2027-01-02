using Microsoft.AspNetCore.SignalR;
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
using Microsoft.EntityFrameworkCore;
using PlanningPoker.Services.Session.InviteLinkService;
using PlanningPoker.Services.Session.Mapping;

namespace PlanningPoker.Services.Session.SessionLifecycleService
{
    public class SessionLifecycleService : ISessionLifecycleService
    {
        private readonly IMemoryCache cache;
        private readonly AppDbContext db;
        private readonly CodeGeneratorService codeGenerator;
        private readonly IJwtTokenGenerator jwtGenerator;
        private readonly IHubContext<LobbyHub> hubContext;
        private readonly IInviteLinkService inviteLinkService;

        public SessionLifecycleService(AppDbContext db, IMemoryCache cache,
            CodeGeneratorService codeGenerator,
            IJwtTokenGenerator jwtGenerator, IHubContext<LobbyHub> hubContext, IInviteLinkService inviteLinkService)
        {
            this.db = db;
            this.cache = cache;
            this.codeGenerator = codeGenerator;
            this.jwtGenerator = jwtGenerator;
            this.hubContext = hubContext;
            this.inviteLinkService = inviteLinkService;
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

                var (inviteLink, base64) = inviteLinkService.Generate(session.InviteCode);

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

                var (inviteLink, base64) = inviteLinkService.Generate(session.InviteCode);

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

            SessionParticipant? existing = null;

            if (userId != null)
                existing = session.Participants
                    .FirstOrDefault(p => p.UserId == userId);

            if (existing == null && participantIdFromToken != null)
                existing = session.Participants
                    .FirstOrDefault(p => p.Id == participantIdFromToken);

            if (existing != null)
            {
                if (existing.ConnectionStatus == ConnectionStatus.Left || existing.ConnectionStatus == ConnectionStatus.Disconnected)
                {
                    existing.ConnectionStatus = ConnectionStatus.Connected;
                    existing.LeftAt = null;
                    await db.SaveChangesAsync();

                    await hubContext.Clients.Group(session.Id.ToString())
                        .SendAsync("ParticipantReconnected", new
                        {
                            participantId = existing.Id,
                            connectionStatus = existing.ConnectionStatus.ToString()
                        });
                }

                string token;
                if (existing.UserId != null)
                {
                    var user = existing.User ?? await db.Users.FindAsync(existing.UserId);
                    if (user == null)
                        throw new NotFoundException("Пользователь не найден");
                    token = jwtGenerator.GenerateToken(user);
                }
                else
                {
                    token = jwtGenerator.GenerateTokenForGuest(existing);
                }

                return new JoinSessionResponse
                {
                    ParticipantId = existing.Id,
                    GuestName = existing.GuestName ?? existing.User?.Username ?? "Создатель",
                    AvatarColor = existing.AvatarColor ?? existing.User?.AvatarColor ?? "#1E7656",
                    SessionId = session.Id,
                    AccessToken = token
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
                ConnectionStatus = ConnectionStatus.Connected,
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

            var guestToken = jwtGenerator.GenerateTokenForGuest(participant);

            return new JoinSessionResponse
            {
                ParticipantId = participant.Id,
                GuestName = participant.GuestName,
                AvatarColor = participant.AvatarColor,
                SessionId = session.Id,
                AccessToken = guestToken
            };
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
                var dto = ParticipantMapper.Map(existingParticipant);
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

                try
                {
                    await db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw new ConflictException("Задача или раунд изменены другим запросом, повторите попытку", ErrorCode.Conflict);
                }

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

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException("Задача или раунд изменены другим запросом, повторите попытку", ErrorCode.Conflict);
            }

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
    }
}
