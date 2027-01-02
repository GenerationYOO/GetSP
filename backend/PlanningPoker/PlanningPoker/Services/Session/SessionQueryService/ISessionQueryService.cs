using PlanningPoker.Contracts.Sessions;

namespace PlanningPoker.Services.Session.SessionQueryService
{
    public interface ISessionQueryService
    {
        Task<SessionDto> GetSessionByCodeAsync(string inviteCode);

        Task<LobbyDto> GetLobbyAsync(Guid sessionId, Guid userId);

        Task<List<LobbyTaskDto>> GetSessionTasksAsync(
            Guid sessionId, Guid userId);
    }
}
