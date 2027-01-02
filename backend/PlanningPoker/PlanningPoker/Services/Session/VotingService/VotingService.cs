using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlanningPoker.Contracts.Voting;
using PlanningPoker.Data;
using PlanningPoker.Exceptions;
using PlanningPoker.Hubs;
using PlanningPoker.Models;
using PlanningPoker.Services.Auth;
using PlanningPoker.Services.Generate;

namespace PlanningPoker.Services.Session.VotingService
{
    public class VotingService : IVotingService
    {
        private readonly AppDbContext db;
        private readonly IHubContext<LobbyHub> hubContext;

        public VotingService(AppDbContext db,
            IHubContext<LobbyHub> hubContext)
        {
            this.db = db;
            this.hubContext = hubContext;
        }

        public async Task<RoundDto> CreateNewRoundAsync(Guid taskId, Guid userId)
        {
            var task = await db.SessionTasks
                .Include(t => t.Session)
                    .ThenInclude(s => s.Participants)
                .Include(t => t.Rounds)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                throw new NotFoundException("Задача не найдена");

            var session = task.Session;

            var isOwner = session.OwnerId == userId;
            var isGuestCreator = session.Participants.Any(p =>
                p.Id == userId && p.Role == ParticipantRole.Creator);

            if (!isOwner && !isGuestCreator)
                throw new ForbiddenException("Только создатель может запустить переголосование");

            var lastRound = task.Rounds.OrderByDescending(r => r.RoundNumber).FirstOrDefault();
            if (lastRound == null ||
                (lastRound.Status != RoundStatus.Revealed && lastRound.Status != RoundStatus.Completed))
                throw new ConflictException("Переголосование доступно только после раскрытия карточек", ErrorCode.RoundNotRevealed);

            var activeRound = task.Rounds.Any(r =>
                r.Status == RoundStatus.Voting || r.Status == RoundStatus.RevealCountdown);
            if (activeRound)
                throw new ConflictException("Для задачи уже есть активный раунд", ErrorCode.Conflict);

            var newRoundNumber = lastRound.RoundNumber + 1;

            var newRound = new VotingRound
            {
                TaskId = task.Id,
                SessionId = session.Id,
                RoundNumber = newRoundNumber,
                Status = RoundStatus.Voting,
                StartedAt = DateTime.UtcNow
            };

            db.VotingRounds.Add(newRound);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException("Раунд изменён другим запросом, повторите попытку", ErrorCode.Conflict);
            }

            if (session.CurrentTaskId != task.Id)
            {
                session.CurrentTaskId = task.Id;
                await db.SaveChangesAsync();
            }

            await hubContext.Clients.Group(session.Id.ToString())
                .SendAsync("NewRoundStarted", new
                {
                    roundId = newRound.Id,
                    roundNumber = newRound.RoundNumber,
                    status = newRound.Status.ToString(),
                    answeredCount = 0,
                    participantsCount = session.Participants.Count(p => p.ConnectionStatus != ConnectionStatus.Left)
                });

            return new RoundDto
            {
                Id = newRound.Id,
                RoundNumber = newRound.RoundNumber,
                Status = newRound.Status.ToString()
            };
        }

        public async Task RevealRoundAsync(Guid roundId, Guid userId)
        {
            var round = await db.VotingRounds
                .Include(r => r.Session)
                    .ThenInclude(s => s.Participants)
                .Include(r => r.Votes)
                .FirstOrDefaultAsync(r => r.Id == roundId);

            if (round == null)
                throw new NotFoundException("Раунд не найден");

            var session = round.Session;

            var isOwner = session.OwnerId == userId;
            var isGuestCreator = session.Participants.Any(p =>
                p.Id == userId && p.Role == ParticipantRole.Creator);

            if (!isOwner && !isGuestCreator)
                throw new ForbiddenException("Только создатель может открыть карточки");

            if (round.Status != RoundStatus.Voting)
                throw new ConflictException("Раунд не в статусе Voting", ErrorCode.RoundNotRevealed);

            if (!round.Votes.Any())
                throw new ConflictException("Сначала должен поступить хотя бы один ответ", ErrorCode.RoundNotRevealed);

            var now = DateTime.UtcNow;
            var revealAt = now.AddSeconds(3);

            round.Status = RoundStatus.RevealCountdown;
            round.RevealStartedAt = now;
            round.RevealedAt = revealAt;

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException("Раунд изменён другим запросом, повторите попытку", ErrorCode.Conflict);
            }

            await hubContext.Clients.Group(session.Id.ToString())
                .SendAsync("RoundUpdated", new
                {
                    roundId = round.Id,
                    status = round.Status.ToString()
                });

            await hubContext.Clients.Group(session.Id.ToString())
                .SendAsync("RevealCountdownStarted", new
                {
                    roundId = round.Id,
                    countdownSeconds = 3,
                    revealAt = revealAt
                });
        }

        public async Task<VoteResponseDto> SubmitVoteAsync(Guid roundId, Guid userId, SubmitVoteRequest request)
        {
            var round = await db.VotingRounds
                .Include(r => r.Session)
                    .ThenInclude(s => s.Participants)
                .Include(r => r.Votes)
                .FirstOrDefaultAsync(r => r.Id == roundId);

            if (round == null)
                throw new NotFoundException("Раунд не найден");

            if (round.Status != RoundStatus.Voting)
                throw new ConflictException("Голосование уже завершено или карточки раскрыты", ErrorCode.RoundNotRevealed);

            var participant = round.Session.Participants
                .FirstOrDefault(p => p.Id == userId || p.UserId == userId);

            if (participant == null)
                throw new ForbiddenException("Вы не являетесь участником этой сессии");

            var specified = (request.Value.HasValue ? 1 : 0)
                          + (!string.IsNullOrEmpty(request.SpecialValue) ? 1 : 0)
                          + (!string.IsNullOrEmpty(request.StringValue) ? 1 : 0);

            if (specified != 1)
                throw new ValidationException("Нужно указать ровно одно из: value, specialValue или stringValue");

            decimal? value = null;
            SpecialValue? special = null;
            string? stringValue = null;

            var deckType = round.Session.DeckType;

            if (request.Value.HasValue)
            {
                if (!CardDecks.IsValidNumeric(deckType, request.Value))
                    throw new ValidationException("Недопустимое числовое значение карточки для выбранного набора");
                value = request.Value.Value;
            }
            else if (!string.IsNullOrEmpty(request.SpecialValue))
            {
                if (!Enum.TryParse<SpecialValue>(request.SpecialValue, true, out var parsed))
                    throw new ValidationException("Недопустимое специальное значение");
                special = parsed;
            }
            else if (!string.IsNullOrEmpty(request.StringValue))
            {
                if (!CardDecks.IsValidString(deckType, request.StringValue))
                    throw new ValidationException("Недопустимое строковое значение карточки для выбранного набора");
                stringValue = request.StringValue;
            }

            var existingVote = round.Votes.FirstOrDefault(v => v.ParticipantId == participant.Id);
            bool isUpdate = existingVote != null;

            if (existingVote != null)
            {
                bool isChanged = existingVote.Value != value
                              || existingVote.SpecialValue != special
                              || existingVote.StringValue != stringValue;

                if (isChanged)
                {
                    db.VoteHistories.Add(new VoteHistory
                    {
                        RoundId = round.Id,
                        ParticipantId = participant.Id,
                        OldValue = existingVote.Value,
                        OldSpecialValue = existingVote.SpecialValue,
                        OldStringValue = existingVote.StringValue,
                        NewValue = value,
                        NewSpecialValue = special,
                        NewStringValue = stringValue,
                        ChangedAt = DateTime.UtcNow
                    });
                }

                existingVote.Value = value;
                existingVote.SpecialValue = special;
                existingVote.StringValue = stringValue;
                existingVote.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                existingVote = new Vote
                {
                    RoundId = round.Id,
                    ParticipantId = participant.Id,
                    Value = value,
                    SpecialValue = special,
                    StringValue = stringValue,
                    SubmittedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                db.Votes.Add(existingVote);
            }

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException pg && pg.SqlState == "23505")
            {
                throw new ConflictException("Голос уже отправлен, попробуйте изменить его", ErrorCode.Conflict);
            }

            var answeredCount = await db.Votes.CountAsync(v => v.RoundId == roundId);
            var participantsCount = round.Session.Participants.Count(p => p.ConnectionStatus != ConnectionStatus.Left);

            var eventName = isUpdate ? "VoteUpdated" : "VoteSubmitted";
            await hubContext.Clients.Group(round.SessionId.ToString())
                .SendAsync(eventName, new
                {
                    roundId = round.Id,
                    participantId = participant.Id,
                    answeredCount = answeredCount,
                    participantsCount = participantsCount,
                    hasAnswered = true
                });

            return new VoteResponseDto
            {
                VoteId = existingVote.Id,
                RoundId = existingVote.RoundId,
                ParticipantId = existingVote.ParticipantId,
                Value = existingVote.Value,
                SpecialValue = existingVote.SpecialValue?.ToString(),
                StringValue = existingVote.StringValue,
                SubmittedAt = existingVote.SubmittedAt,
                UpdatedAt = existingVote.UpdatedAt
            };
        }
    }
}
