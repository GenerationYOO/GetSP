using PlanningPoker.Models;

namespace PlanningPoker.Services.Session.Mapping;

public static class ParticipantMapper
{
    public static ParticipantDto Map(SessionParticipant p) => new()
    {
        ParticipantId = p.Id,
        Name = p.User?.Username ?? p.GuestName ?? "Гость",
        AvatarColor = p.User?.AvatarColor ?? p.AvatarColor ?? "#1E7656",
        Role = p.Role.ToString(),
        IsGuest = p.UserId == null
    };
}