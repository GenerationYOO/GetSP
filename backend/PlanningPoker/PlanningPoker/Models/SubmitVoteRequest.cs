namespace PlanningPoker.Contracts.Voting;

public class SubmitVoteRequest
{
    public decimal? Value { get; set; }
    public string? SpecialValue { get; set; }
}