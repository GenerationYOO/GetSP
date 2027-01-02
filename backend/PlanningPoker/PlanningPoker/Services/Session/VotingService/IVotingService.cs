using PlanningPoker.Contracts.Voting;

namespace PlanningPoker.Services.Session.VotingService
{
    public interface IVotingService
    {
        Task<VoteResponseDto> SubmitVoteAsync(
        Guid roundId, Guid userId, SubmitVoteRequest request);

        Task RevealRoundAsync(Guid roundId, Guid userId);

        Task<RoundDto> CreateNewRoundAsync(Guid taskId, Guid userId);
    }
}
