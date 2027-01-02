namespace PlanningPoker.Contracts.Sessions;

public class UpcomingTaskDto
{
    public Guid Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Project { get; set; }
    public List<string> Tags { get; set; } = new();
    public string? Reporter { get; set; }
    public string? Assignee { get; set; }
    public int Priority { get; set; }
}