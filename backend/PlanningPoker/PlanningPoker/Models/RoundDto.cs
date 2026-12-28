namespace PlanningPoker.Contracts.Voting;

public class RoundDto
{
    public Guid Id { get; set; }
    public int RoundNumber { get; set; }
    public string Status { get; set; } = string.Empty;
}