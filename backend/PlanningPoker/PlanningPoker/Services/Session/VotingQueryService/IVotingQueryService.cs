using PlanningPoker.Contracts.Voting;
using PlanningPoker.Models;

namespace PlanningPoker.Services.Session.VotingQueryService
{
    public interface IVotingQueryService
    {
        Task<VotingStateDto> GetVotingStateAsync(
            Guid sessionId, Guid userId);

        Task<RoundStatisticsDto> GetStatisticsAsync(
            Guid roundId, Guid userId);

        Task<VotesResponseDto> GetVotesAsync(
            Guid roundId, Guid userId);
    }
}
