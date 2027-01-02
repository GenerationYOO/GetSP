using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PlanningPoker.Data;
using PlanningPoker.Hubs;
using PlanningPoker.Models;

namespace PlanningPoker.Services.Background;

public class RevealBackgroundService : BackgroundService
{
    private readonly IServiceProvider serviceProvider;
    private readonly ILogger<RevealBackgroundService> logger;

    public RevealBackgroundService(IServiceProvider serviceProvider, ILogger<RevealBackgroundService> logger)
    {
        this.serviceProvider = serviceProvider;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<LobbyHub>>();

                var now = DateTime.UtcNow;

                var roundsToReveal = await db.VotingRounds
                    .Include(r => r.Session)
                        .ThenInclude(s => s.Participants)
                    .Include(r => r.Votes)
                    .Where(r => r.Status == RoundStatus.RevealCountdown && r.RevealedAt <= now)
                    .ToListAsync(stoppingToken);

                if (roundsToReveal.Any())
                {
                    foreach (var round in roundsToReveal)
                    {
                        round.Status = RoundStatus.Revealed;
                        var statistics = CalculateStatistics(round);
                        db.RoundStatistics.Add(statistics);
                    }

                    await db.SaveChangesAsync(stoppingToken);

                    foreach (var round in roundsToReveal)
                    {
                        var group = round.SessionId.ToString();

                        await hubContext.Clients.Group(group)
                            .SendAsync("RoundUpdated", new
                            {
                                roundId = round.Id,
                                status = round.Status.ToString()
                            }, stoppingToken);

                        await hubContext.Clients.Group(group)
                            .SendAsync("CardsRevealed", new
                            {
                                roundId = round.Id,
                                status = round.Status.ToString()
                            }, stoppingToken);

                        await hubContext.Clients.Group(group)
                            .SendAsync("StatisticsUpdated", new
                            {
                                roundId = round.Id
                            }, stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка в RevealBackgroundService");
            }

            await Task.Delay(1000, stoppingToken);
        }
    }

    private static RoundStatistics CalculateStatistics(VotingRound round)
    {
        var votes = round.Votes.ToList();
        var numeric = votes
            .Where(v => v.Value.HasValue)
            .Select(v => v.Value!.Value)
            .OrderBy(x => x)
            .ToList();

        var distribution = numeric
            .GroupBy(x => x)
            .Select(g => new { Value = g.Key, Count = g.Count() })
            .OrderBy(x => x.Value)
            .ToList();

        decimal? median = null, average = null, min = null, max = null, range = null;
        var modes = new List<decimal>();

        if (numeric.Any())
        {
            average = numeric.Average();
            min = numeric.First();
            max = numeric.Last();
            range = max - min;

            int n = numeric.Count;
            median = n % 2 == 1
                ? numeric[n / 2]
                : (numeric[n / 2 - 1] + numeric[n / 2]) / 2m;

            var grouped = numeric.GroupBy(x => x).OrderByDescending(g => g.Count()).ToList();
            var maxCount = grouped.First().Count();
            modes = grouped.Where(g => g.Count() == maxCount).Select(g => g.Key).ToList();
        }

        var cannotEstimate = votes.Count(v => v.SpecialValue == SpecialValue.CannotEstimate);
        var needBreak = votes.Count(v => v.SpecialValue == SpecialValue.NeedBreak);

        var participantsCount = round.Session.Participants
            .Count(p => p.ConnectionStatus != ConnectionStatus.Left);

        var noAnswer = participantsCount - votes.Count;

        return new RoundStatistics
        {
            RoundId = round.Id,
            Mode = modes.Any() ? System.Text.Json.JsonSerializer.Serialize(modes) : null,
            Median = median,
            Average = average,
            MinValue = min,
            MaxValue = max,
            Range = range,
            NumericVotesCount = numeric.Count,
            CannotEstimateCount = cannotEstimate,
            NeedBreakCount = needBreak,
            NoAnswerCount = noAnswer,
            CalculatedAt = DateTime.UtcNow,
            Distribution = distribution.Any()
                ? System.Text.Json.JsonSerializer.Serialize(distribution)
                : null,
        };
    }
}