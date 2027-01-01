namespace PlanningPoker.Models;

public class Vote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RoundId { get; set; }
    public VotingRound Round { get; set; } = null!;
    public Guid ParticipantId { get; set; }
    public SessionParticipant Participant { get; set; } = null!;
    public decimal? Value { get; set; }
    public SpecialValue? SpecialValue { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? StringValue { get; set; }
}