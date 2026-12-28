namespace PlanningPoker.Contracts.Voting;

public class VotingStateDto
{
    public Guid SessionId { get; set; }
    public CurrentTaskDto? CurrentTask { get; set; }
    public List<VotingParticipantDto> Participants { get; set; } = new();
    public RoundDto? Round { get; set; }
    public int AnsweredCount { get; set; }
    public int ParticipantsCount { get; set; }
    public object? MyVote { get; set; }
    public RoundStatisticsDto? Statistics { get; set; }
}