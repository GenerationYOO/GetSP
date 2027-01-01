using PlanningPoker.Models;
public class VoteHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RoundId { get; set; }
    public VotingRound Round { get; set; } = null!;
    public Guid ParticipantId { get; set; }
    public SessionParticipant Participant { get; set; } = null!;
    public decimal? OldValue { get; set; }
    public SpecialValue? OldSpecialValue { get; set; }
    public decimal? NewValue { get; set; }
    public SpecialValue? NewSpecialValue { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public string? OldStringValue { get; set; }
    public string? NewStringValue { get; set; }
}