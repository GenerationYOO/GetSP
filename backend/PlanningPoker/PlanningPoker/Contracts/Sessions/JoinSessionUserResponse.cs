namespace PlanningPoker.Contracts.Sessions;

public class JoinSessionUserResponse
{
    public Guid ParticipantId { get; set; }
    public Guid SessionId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}