using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PlanningPoker.Contracts.Auth;
using PlanningPoker.Contracts.Sessions;
using PlanningPoker.Contracts.Voting;
using PlanningPoker.Data;
using PlanningPoker.Exceptions;
using PlanningPoker.Hubs;
using PlanningPoker.Models;
using PlanningPoker.Services.Auth;
using PlanningPoker.Services.Generate;
using QRCoder;
using PlanningPoker.Services.Session.SessionLifecycleService;
using PlanningPoker.Services.Session.SessionQueryService;
using PlanningPoker.Services.Session.VotingQueryService;
using PlanningPoker.Services.Session.VotingService;

namespace PlanningPoker.Services.Session;

public class SessionService : ISessionService
{
    private readonly ISessionLifecycleService lifecycleService;
    private readonly ISessionQueryService queryService;
    private readonly IVotingService votingService;
    private readonly IVotingQueryService votingQueryService;

    public SessionService(
        ISessionLifecycleService lifecycleService,
        ISessionQueryService queryService,
        IVotingService votingService,
        IVotingQueryService votingQueryService)
    {
        this.lifecycleService = lifecycleService;
        this.queryService = queryService;
        this.votingService = votingService;
        this.votingQueryService = votingQueryService;
    }

    public async Task<SessionDto> GetSessionByCodeAsync(string inviteCode)
    {
        return await queryService.GetSessionByCodeAsync(inviteCode);
    }

    public async Task<CreateSessionResponse> CreateSessionAsync(CreateSessionRequest request, Guid userId)
    {
        return await lifecycleService.CreateSessionAsync(request, userId);
    }

    public async Task<JoinSessionResponse> JoinAsGuestAsync(string inviteCode, JoinSessionRequest request, Guid? userId = null, Guid? participantIdFromToken = null)
    {
        return await lifecycleService.JoinAsGuestAsync(inviteCode, request, userId, participantIdFromToken);
    }

    public async Task<CreateGuestSessionResponse> CreateGuestSessionAsync(CreateGuestSessionRequest request)
    {
        return await lifecycleService.CreateGuestSessionAsync(request);
    }

    public async Task<LobbyDto> GetLobbyAsync(Guid sessionId, Guid userId)
    {
        return await queryService.GetLobbyAsync(sessionId, userId);
    }

    public async Task<JoinSessionUserResponse> JoinAsUserAsync(string inviteCode, Guid userId)
    {
        return await lifecycleService.JoinAsUserAsync(inviteCode, userId);
    }

    public async Task StartSessionAsync(Guid sessionId, Guid userId)
    {
        await lifecycleService.StartSessionAsync(sessionId, userId);
    }

    public async Task<List<LobbyTaskDto>> GetSessionTasksAsync(Guid sessionId, Guid userId)
    {
        return await queryService.GetSessionTasksAsync(sessionId, userId);
    }

    public async Task RemoveParticipantAsync(Guid sessionId, Guid participantId, Guid requesterId)
    {
        await lifecycleService.RemoveParticipantAsync(sessionId, participantId, requesterId);
    }

    public async Task LeaveSessionAsync(Guid sessionId, Guid participantId)
    {
        await lifecycleService.LeaveSessionAsync(sessionId, participantId);
    }

    public async Task<VotingStateDto> GetVotingStateAsync(Guid sessionId, Guid userId)
    {
        return await votingQueryService.GetVotingStateAsync(sessionId, userId);
    }

    public async Task<VoteResponseDto> SubmitVoteAsync(Guid roundId, Guid userId, SubmitVoteRequest request)
    {
        return await votingService.SubmitVoteAsync(roundId, userId, request);
    }

    public async Task NextTaskAsync(Guid sessionId, Guid userId, decimal? finalStoryPoints)
    {
        await lifecycleService.NextTaskAsync(sessionId, userId, finalStoryPoints);
    }

    public async Task RevealRoundAsync(Guid roundId, Guid userId)
    {
        await votingService.RevealRoundAsync(roundId, userId);
    }

    public async Task<List<UpcomingTaskDto>> GetUpcomingTasksAsync(Guid sessionId, Guid userId)
    {
        return await queryService.GetUpcomingTasksAsync(sessionId, userId);
    }

    public async Task<RoundDto> CreateNewRoundAsync(Guid taskId, Guid userId)
    {
        return await votingService.CreateNewRoundAsync(taskId, userId);
    }

    public async Task<RoundStatisticsDto> GetStatisticsAsync(Guid roundId, Guid userId)
    {
        return await votingQueryService.GetStatisticsAsync(roundId, userId);
    }

    public async Task<VotesResponseDto> GetVotesAsync(Guid roundId, Guid userId)
    {
        return await votingQueryService.GetVotesAsync(roundId, userId);
    }
}