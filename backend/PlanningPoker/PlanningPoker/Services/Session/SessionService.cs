using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlanningPoker.Contracts.Auth;
using PlanningPoker.Contracts.Sessions;
using PlanningPoker.Data;
using PlanningPoker.Exceptions;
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

    public SessionService(AppDbContext db, IMemoryCache cache, CodeGeneratorService codeGenerator, IConfiguration configuration, IJwtTokenGenerator jwtGenerator)
    {
        this.db = db;
        this.cache = cache;
        this.codeGenerator = codeGenerator;
        this.configuration = configuration;
        this.jwtGenerator = jwtGenerator;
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
                Status = Models.SessionStatus.Active,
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

    public async Task<JoinSessionResponse> JoinAsGuestAsync(string inviteCode, JoinSessionRequest request)
    {
        if (!AvatarPalette.IsValid(request.AvatarColor))
            throw new ValidationException("Недопустимый цвет аватарки.");
        var session = await db.Sessions
            .FirstOrDefaultAsync(s => s.InviteCode == inviteCode);

        if (session == null)
            throw new NotFoundException("Сессия с таким кодом не найдена");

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
                Status = Models.SessionStatus.Active,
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
        var qrCodeBytes = qrCode.GetGraphic(20);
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

        return new JoinSessionUserResponse
        {
            ParticipantId = participant.Id,
            SessionId = session.Id,
            Username = user.Username,
            AvatarColor = user.AvatarColor,
            Role = participant.Role.ToString()
        };
    }
}