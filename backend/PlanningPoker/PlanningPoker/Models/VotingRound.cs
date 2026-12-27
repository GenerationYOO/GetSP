namespace PlanningPoker.Models;

public class VotingRound
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TaskId { get; set; }
    public SessionTask Task { get; set; } = null!;
    public Guid SessionId { get; set; }
    public Session Session { get; set; } = null!;
    public int RoundNumber { get; set; }
    public RoundStatus Status { get; set; } = RoundStatus.Voting;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevealStartedAt { get; set; }
    public DateTime? RevealedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    public ICollection<RoundStatistics> Statistics { get; set; } = new List<RoundStatistics>();
    public ICollection<TaskFinalEstimate> FinalEstimates { get; set; } = new List<TaskFinalEstimate>();
}