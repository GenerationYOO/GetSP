using PlanningPoker.Contracts.Sessions;

namespace PlanningPoker.Services.Session.SessionQueryService
{
    public interface ISessionQueryService
    {
        public Task<SessionDto> GetSessionByCodeAsync(string inviteCode);

        public Task<LobbyDto> GetLobbyAsync(Guid sessionId, Guid userId);

        public Task<List<LobbyTaskDto>> GetSessionTasksAsync(
            Guid sessionId, Guid userId);
        public Task<List<UpcomingTaskDto>> GetUpcomingTasksAsync(Guid sessionId, Guid userId);
    }
}
