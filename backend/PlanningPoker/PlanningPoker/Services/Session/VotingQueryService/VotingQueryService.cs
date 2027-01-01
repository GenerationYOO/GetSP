using Microsoft.EntityFrameworkCore;
using PlanningPoker.Contracts.Voting;
using PlanningPoker.Data;
using PlanningPoker.Exceptions;
using PlanningPoker.Models;

namespace PlanningPoker.Services.Session.VotingQueryService
{
    public class VotingQueryService : IVotingQueryService
    {
        private readonly AppDbContext db;

        public VotingQueryService(AppDbContext db)
        {
            this.db = db;
        }

        public async Task<RoundStatisticsDto> GetStatisticsAsync(Guid roundId, Guid userId)
        {
            var round = await db.VotingRounds
                .Include(r => r.Session)
                    .ThenInclude(s => s.Participants)
                .Include(r => r.Statistics)
                .FirstOrDefaultAsync(r => r.Id == roundId);

            if (round == null)
                throw new NotFoundException("Раунд не найден");

            var session = round.Session;

            var isOwner = session.OwnerId == userId;
            var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

            if (!isOwner && !isParticipant)
                throw new ForbiddenException("Вы не являетесь участником этой сессии");

            var isRevealed = round.Status == RoundStatus.Revealed || round.Status == RoundStatus.Completed;
            if (!isRevealed)
                throw new ConflictException("Статистика доступна только после раскрытия карточек", ErrorCode.RoundNotRevealed);

            var stat = round.Statistics.OrderByDescending(s => s.CalculatedAt).FirstOrDefault();
            if (stat == null)
                throw new NotFoundException("Статистика для этого раунда не найдена");

            return new RoundStatisticsDto
            {
                Mode = string.IsNullOrEmpty(stat.Mode)
                    ? new List<decimal>()
                    : System.Text.Json.JsonSerializer.Deserialize<List<decimal>>(stat.Mode) ?? new List<decimal>(),
                Median = stat.Median,
                Average = stat.Average,
                MinValue = stat.MinValue,
                MaxValue = stat.MaxValue,
                Range = stat.Range,
                NumericVotesCount = stat.NumericVotesCount,
                CannotEstimateCount = stat.CannotEstimateCount,
                NeedBreakCount = stat.NeedBreakCount,
                NoAnswerCount = stat.NoAnswerCount,
                Distribution = string.IsNullOrEmpty(stat.Distribution)
                    ? new List<DistributionItemDto>()
                    : System.Text.Json.JsonSerializer.Deserialize<List<DistributionItemDto>>(stat.Distribution) ?? new List<DistributionItemDto>()
            };
        }

        public async Task<VotesResponseDto> GetVotesAsync(Guid roundId, Guid userId)
        {
            var round = await db.VotingRounds
                .Include(r => r.Session)
                    .ThenInclude(s => s.Participants)
                        .ThenInclude(p => p.User)
                .Include(r => r.Votes)
                .FirstOrDefaultAsync(r => r.Id == roundId);

            if (round == null)
                throw new NotFoundException("Раунд не найден");

            var session = round.Session;

            var isOwner = session.OwnerId == userId;
            var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

            if (!isOwner && !isParticipant)
                throw new ForbiddenException("Вы не являетесь участником этой сессии");

            var isRevealed = round.Status == RoundStatus.Revealed || round.Status == RoundStatus.Completed;

            var votes = session.Participants
                .Where(p => p.ConnectionStatus != ConnectionStatus.Left)
                .Select(p =>
                {
                    var vote = round.Votes.FirstOrDefault(v => v.ParticipantId == p.Id);

                    return new VoteItemDto
                    {
                        ParticipantId = p.Id,
                        ParticipantName = p.User != null ? p.User.Username : (p.GuestName ?? "Гость"),
                        HasAnswered = vote != null,
                        Value = isRevealed ? vote?.Value : null,
                        SpecialValue = isRevealed ? vote?.SpecialValue?.ToString() : null,
                        StringValue = isRevealed ? vote?.StringValue : null
                    };
                }).ToList();

            return new VotesResponseDto
            {
                RoundId = round.Id,
                IsRevealed = isRevealed,
                Votes = votes
            };
        }

        public async Task<VotingStateDto> GetVotingStateAsync(Guid sessionId, Guid userId)
        {
            var session = await db.Sessions
                .Include(s => s.Participants)
                    .ThenInclude(p => p.User)
                .Include(s => s.CurrentTask)
                .Include(s => s.Tasks)
                .Include(s => s.Rounds)
                    .ThenInclude(r => r.Votes)
                .Include(s => s.Rounds)
                    .ThenInclude(r => r.Statistics)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                throw new NotFoundException("Сессия не найдена");

            var isOwner = session.OwnerId == userId;
            var isParticipant = session.Participants.Any(p => p.Id == userId || p.UserId == userId);

            if (!isOwner && !isParticipant)
                throw new ForbiddenException("Вы не являетесь участником этой сессии");

            var currentRound = session.CurrentTaskId == null
                ? null
                : session.Rounds
                    .Where(r => r.TaskId == session.CurrentTaskId)
                    .OrderByDescending(r => r.RoundNumber)
                    .FirstOrDefault(r => r.Status != RoundStatus.Completed);

            var isRevealed = currentRound != null &&
                             (currentRound.Status == RoundStatus.Revealed || currentRound.Status == RoundStatus.Completed);

            var votes = currentRound?.Votes.ToList() ?? new List<Vote>();

            var currentParticipant = session.Participants
                .FirstOrDefault(p => p.Id == userId || p.UserId == userId);

            var currentRole = currentParticipant?.Role.ToString() ?? "Creator";

            var upcomingTasks = session.Tasks
                .Where(t => t.Order > (session.CurrentTask?.Order ?? 0))
                .OrderBy(t => t.Order)
                .Take(3)
                .Select(t => MapToCurrentTaskDto(t))
                .ToList();

            var currentTaskNumber = session.CurrentTask != null
                ? session.Tasks.OrderBy(t => t.Order).ToList().IndexOf(session.CurrentTask) + 1
                : 0;

            var totalTasksCount = session.Tasks.Count;

            var participants = session.Participants
                .Where(p => p.ConnectionStatus != ConnectionStatus.Left)
                .OrderBy(p => p.Role == ParticipantRole.Creator ? 0 : 1)
                .ThenBy(p => p.JoinedAt)
                .Select(p =>
                {
                    var vote = votes.FirstOrDefault(v => v.ParticipantId == p.Id);
                    var isSelf = p.Id == currentParticipant?.Id;

                    VoteValueDto? answer = null;
                    if (isRevealed || isSelf)
                    {
                        if (vote != null)
                            answer = new VoteValueDto
                            {
                                Value = vote.Value,
                                SpecialValue = vote.SpecialValue?.ToString(),
                                StringValue = vote.StringValue
                            };
                    }

                    return new VotingParticipantDto
                    {
                        Id = p.Id,
                        Name = p.User != null ? p.User.Username : (p.GuestName ?? "Гость"),
                        AvatarColor = p.User != null ? p.User.AvatarColor : (p.AvatarColor ?? "#1E7656"),
                        Role = p.Role.ToString(),
                        HasAnswered = vote != null,
                        ConnectionStatus = p.ConnectionStatus.ToString(),
                        Answer = answer
                    };
                }).ToList();

            var myVoteEntity = currentParticipant != null
                ? votes.FirstOrDefault(v => v.ParticipantId == currentParticipant.Id)
                : null;

            var myVote = myVoteEntity != null
                ? new VoteValueDto
                {
                    Value = myVoteEntity.Value,
                    SpecialValue = myVoteEntity.SpecialValue?.ToString(),
                    StringValue = myVoteEntity.StringValue
                }
                : null;

            RoundStatisticsDto? statistics = null;
            if (isRevealed && currentRound != null)
            {
                var stat = currentRound.Statistics.OrderByDescending(s => s.CalculatedAt).FirstOrDefault();
                if (stat != null)
                {
                    statistics = new RoundStatisticsDto
                    {
                        Mode = string.IsNullOrEmpty(stat.Mode)
                            ? new List<decimal>()
                            : System.Text.Json.JsonSerializer.Deserialize<List<decimal>>(stat.Mode) ?? new List<decimal>(),
                        Median = stat.Median,
                        Average = stat.Average,
                        MinValue = stat.MinValue,
                        MaxValue = stat.MaxValue,
                        Range = stat.Range,
                        NumericVotesCount = stat.NumericVotesCount,
                        CannotEstimateCount = stat.CannotEstimateCount,
                        NeedBreakCount = stat.NeedBreakCount,
                        NoAnswerCount = stat.NoAnswerCount,
                        Distribution = string.IsNullOrEmpty(stat.Distribution)
                            ? new List<DistributionItemDto>()
                            : System.Text.Json.JsonSerializer
                            .Deserialize<List<DistributionItemDto>>(stat.Distribution)
                            ?? new List<DistributionItemDto>()
                    };
                }
            }
            return new VotingStateDto
            {
                SessionId = session.Id,
                CurrentTask = session.CurrentTask == null ? null : MapToCurrentTaskDto(session.CurrentTask),
                Participants = participants,
                Round = currentRound == null ? null : new RoundDto
                {
                    Id = currentRound.Id,
                    RoundNumber = currentRound.RoundNumber,
                    Status = currentRound.Status.ToString()
                },
                AnsweredCount = votes.Count,
                ParticipantsCount = participants.Count,
                MyVote = myVote,
                Statistics = statistics,
                UpcomingTasks = upcomingTasks,
                MyRole = currentRole,
                TotalTasksCount = totalTasksCount,
                CurrentTaskNumber = currentTaskNumber,
                DeckType = session.DeckType.ToString()
            };
        }

        private CurrentTaskDto MapToCurrentTaskDto(SessionTask task)
        {
            return new CurrentTaskDto
            {
                Id = task.Id,
                ExternalId = task.ExternalId,
                Title = task.Title,
                Description = task.Description,
                Priority = (int)task.Priority,
                Tags = string.IsNullOrEmpty(task.Tags)
                    ? new List<string>()
                    : task.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(t => t.Trim())
                        .ToList(),
                Reporter = task.Reporter,
                Assignee = task.Assignee,
                CreatedAtSource = task.CreatedAtSource,
                UpdatedAtSource = task.UpdatedAtSource
            };
        }
    }
}
