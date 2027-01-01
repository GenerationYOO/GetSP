namespace PlanningPoker.Contracts.Voting;

public class VotingStateDto
{
    public Guid SessionId { get; set; }
    public CurrentTaskDto? CurrentTask { get; set; }
    public List<CurrentTaskDto> UpcomingTasks { get; set; } = new();
    public List<VotingParticipantDto> Participants { get; set; } = new();
    public RoundDto? Round { get; set; }
    public int AnsweredCount { get; set; }
    public int ParticipantsCount { get; set; }
    public VoteValueDto? MyVote { get; set; }
    public RoundStatisticsDto? Statistics { get; set; }
    public string MyRole { get; set; } = string.Empty;
    public int TotalTasksCount { get; set; }
    public int CurrentTaskNumber { get; set; }
    public string DeckType { get; set; } = string.Empty;
}