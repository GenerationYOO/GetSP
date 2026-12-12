namespace PlanningPoker.Contracts.Sessions;

public class LobbyParticipantDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string ConnectionStatus { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; }
}