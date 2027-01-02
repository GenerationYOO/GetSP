using PlanningPoker.Contracts.Sessions;
using PlanningPoker.Contracts.Voting;
using PlanningPoker.Models;

namespace PlanningPoker.Services.Session;

public interface ISessionService
{
    public Task<CreateSessionResponse> CreateSessionAsync(CreateSessionRequest request, Guid userId);
    public Task<SessionDto> GetSessionByCodeAsync(string inviteCode);
    public Task<JoinSessionResponse> JoinAsGuestAsync(string inviteCode, JoinSessionRequest request, Guid? userId = null, Guid? participantIdFromToken = null);
    public Task<CreateGuestSessionResponse> CreateGuestSessionAsync(CreateGuestSessionRequest request);
    public Task<JoinSessionUserResponse> JoinAsUserAsync(string inviteCode, Guid userId);
    public Task<LobbyDto> GetLobbyAsync(Guid sessionId, Guid userId);
    public Task StartSessionAsync(Guid sessionId, Guid userId);
    public Task<List<UpcomingTaskDto>> GetUpcomingTasksAsync(Guid sessionId, Guid userId);
    public Task<List<LobbyTaskDto>> GetSessionTasksAsync(Guid sessionId, Guid userId);
    public Task RemoveParticipantAsync(Guid sessionId, Guid participantId, Guid requesterId);
    public Task LeaveSessionAsync(Guid sessionId, Guid participantId);
    public Task<VotingStateDto> GetVotingStateAsync(Guid sessionId, Guid userId);
    public Task<VoteResponseDto> SubmitVoteAsync(Guid roundId, Guid userId, SubmitVoteRequest request);
    public Task NextTaskAsync(Guid sessionId, Guid userId, decimal? finalStoryPoints);
    public Task RevealRoundAsync(Guid roundId, Guid userId);
    public Task<RoundDto> CreateNewRoundAsync(Guid taskId, Guid userId);
    public Task<RoundStatisticsDto> GetStatisticsAsync(Guid roundId, Guid userId);
    public Task<VotesResponseDto> GetVotesAsync(Guid roundId, Guid userId);
}