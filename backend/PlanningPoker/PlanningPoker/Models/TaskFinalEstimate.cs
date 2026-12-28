namespace PlanningPoker.Models;

public class TaskFinalEstimate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TaskId { get; set; }
    public SessionTask Task { get; set; } = null!;
    public decimal FinalStoryPoints { get; set; }
    public Guid RoundId { get; set; }
    public VotingRound Round { get; set; } = null!;
    public DateTime FixedAt { get; set; } = DateTime.UtcNow;
}