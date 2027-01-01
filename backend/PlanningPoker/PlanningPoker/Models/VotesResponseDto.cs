namespace PlanningPoker.Models;

public class VotesResponseDto
{
    public Guid RoundId { get; set; }
    public bool IsRevealed { get; set; }
    public List<VoteItemDto> Votes { get; set; } = new();
}

