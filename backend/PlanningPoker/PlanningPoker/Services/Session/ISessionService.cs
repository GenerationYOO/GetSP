using PlanningPoker.Contracts.Sessions;

namespace PlanningPoker.Services.Session;

public interface ISessionService
{
    public Task<CreateSessionResponse> CreateSessionAsync(CreateSessionRequest request, Guid userId);
    public Task<SessionDto> GetSessionByCodeAsync(string inviteCode);
    public Task<JoinSessionResponse> JoinAsGuestAsync(string inviteCode, JoinSessionRequest request);
    public Task<CreateGuestSessionResponse> CreateGuestSessionAsync(CreateGuestSessionRequest request);
    public Task<JoinSessionUserResponse> JoinAsUserAsync(string inviteCode, Guid userId);
}