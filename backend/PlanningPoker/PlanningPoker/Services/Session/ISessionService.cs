using PlanningPoker.Contracts.Sessions;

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
    public Task<List<LobbyTaskDto>> GetSessionTasksAsync(Guid sessionId, Guid userId);
    public Task RemoveParticipantAsync(Guid sessionId, Guid participantId, Guid requesterId);
    public Task LeaveSessionAsync(Guid sessionId, Guid participantId);
}