using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlanningPoker.Contracts.Sessions;
using PlanningPoker.Data;
using PlanningPoker.Exceptions;
using PlanningPoker.Hubs;
using PlanningPoker.Models;
using PlanningPoker.Services.Auth;
using PlanningPoker.Services.Generate;
using PlanningPoker.Services.Session.InviteLinkService;
using PlanningPoker.Services.Session.Mapping;


namespace PlanningPoker.Services.Session.SessionQueryService
{
    public class SessionQueryService : ISessionQueryService
    {
        private readonly IConfiguration configuration;
        private readonly IMemoryCache cache;
        private readonly AppDbContext db;
        private readonly CodeGeneratorService codeGenerator;
        private readonly IJwtTokenGenerator jwtGenerator;
        private readonly IHubContext<LobbyHub> hubContext;
        private readonly IInviteLinkService inviteLinkService;

        public SessionQueryService(AppDbContext db, IMemoryCache cache,
            CodeGeneratorService codeGenerator, IConfiguration configuration,
            IJwtTokenGenerator jwtGenerator, IHubContext<LobbyHub> hubContext, IInviteLinkService inviteLinkService)
        {
            this.db = db;
            this.cache = cache;
            this.codeGenerator = codeGenerator;
            this.configuration = configuration;
            this.jwtGenerator = jwtGenerator;
            this.hubContext = hubContext;
            this.inviteLinkService = inviteLinkService;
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

            var (inviteLink, base64) = inviteLinkService.Generate(session.InviteCode);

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
                Participants = session.Participants
                    .Select(ParticipantMapper.Map)
                    .ToList()
            };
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

        public async Task<List<UpcomingTaskDto>> GetUpcomingTasksAsync(Guid sessionId, Guid userId)
        {
            var session = await db.Sessions
                .Include(s => s.Participants)
                .Include(s => s.Tasks)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                throw new NotFoundException("Сессия не найдена");

            var isOwner = session.OwnerId == userId;
            var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

            if (!isOwner && !isParticipant)
                throw new ForbiddenException("Вы не являетесь участником этой сессии");

            var currentOrder = session.CurrentTaskId.HasValue
                ? session.Tasks.FirstOrDefault(t => t.Id == session.CurrentTaskId.Value)?.Order ?? 0
                : 0;

            var upcomingTasks = session.Tasks
                .Where(t => t.Order > currentOrder)
                .OrderBy(t => t.Order)
                .Select(t => new UpcomingTaskDto
                {
                    Id = t.Id,
                    ExternalId = t.ExternalId,
                    Title = t.Title,
                    Description = t.Description,
                    Project = t.Project,
                    Tags = string.IsNullOrEmpty(t.Tags)
                        ? new List<string>()
                        : t.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => x.Trim())
                            .ToList(),
                    Reporter = t.Reporter,
                    Assignee = t.Assignee,
                    Priority = (int)t.Priority
                })
                .ToList();

            return upcomingTasks;
        }
    }
}
