namespace PlanningPoker.Models;

public class Session
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public Guid? OwnerId { get; set; }
    public User? Owner { get; set; }
    public string InviteCode { get; set; } = string.Empty;
    public SessionStatus Status { get; set; } = SessionStatus.Lobby;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? UpdatedAt { get; set; } 
    public Guid? CurrentTaskId { get; set; }
    public SessionTask? CurrentTask { get; set; }
    public ICollection<VotingRound> Rounds { get; set; } = new List<VotingRound>();
    public ICollection<SessionTask> Tasks { get; set; } = new List<SessionTask>();
    public DeckType DeckType { get; set; } = DeckType.ModifiedFibonacci;
    public ICollection<SessionParticipant> Participants { get; set; } = new List<SessionParticipant>();
}