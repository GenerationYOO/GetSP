namespace PlanningPoker.Contracts.Voting;

public class VotingParticipantDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool HasAnswered { get; set; }
    public object? Answer { get; set; }
    public string ConnectionStatus { get; set; } = string.Empty;
}