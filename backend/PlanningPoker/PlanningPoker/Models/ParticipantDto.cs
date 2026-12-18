namespace PlanningPoker.Models;
public class ParticipantDto
{
    public Guid ParticipantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsGuest { get; set; }
}

