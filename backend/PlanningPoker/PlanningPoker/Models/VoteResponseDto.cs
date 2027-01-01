namespace PlanningPoker.Contracts.Voting;

public class VoteResponseDto
{
    public Guid VoteId { get; set; }
    public Guid RoundId { get; set; }
    public Guid ParticipantId { get; set; }
    public decimal? Value { get; set; }
    public string? SpecialValue { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? StringValue { get; set; }
}