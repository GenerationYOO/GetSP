namespace PlanningPoker.Contracts.Sessions;

public class LobbyTaskDto
{
    public Guid Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string? Tags { get; set; }
    public string? Reporter { get; set; }
    public string? Assignee { get; set; }
    public DateTime? CreatedAtSource { get; set; }
    public DateTime? UpdatedAtSource { get; set; }
}