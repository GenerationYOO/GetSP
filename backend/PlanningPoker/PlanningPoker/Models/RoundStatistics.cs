namespace PlanningPoker.Models;

public class RoundStatistics
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RoundId { get; set; }
    public VotingRound Round { get; set; } = null!;
    public string? Mode { get; set; }
    public decimal? Median { get; set; }
    public decimal? Average { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public decimal? Range { get; set; }
    public int NumericVotesCount { get; set; }
    public int CannotEstimateCount { get; set; }
    public int NeedBreakCount { get; set; }
    public int NoAnswerCount { get; set; }
    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;
    public string? Distribution { get; set; }
}