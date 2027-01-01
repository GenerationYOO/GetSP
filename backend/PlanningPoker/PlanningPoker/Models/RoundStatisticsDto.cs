namespace PlanningPoker.Contracts.Voting;

public class RoundStatisticsDto
{
    public List<decimal> Mode { get; set; } = new();
    public List<DistributionItemDto> Distribution { get; set; } = new();
    public decimal? Median { get; set; }
    public decimal? Average { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public decimal? Range { get; set; }
    public int NumericVotesCount { get; set; }
    public int CannotEstimateCount { get; set; }
    public int NeedBreakCount { get; set; }
    public int NoAnswerCount { get; set; }
}