namespace PlanningPoker.Models;
public class VoteItemDto
{
    public Guid ParticipantId { get; set; }
    public string ParticipantName { get; set; } = string.Empty;
    public decimal? Value { get; set; }
    public string? SpecialValue { get; set; }
    public string? StringValue { get; set; }
    public bool HasAnswered { get; set; }
}
