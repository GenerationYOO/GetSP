using PlanningPoker.Contracts.Sessions;

namespace PlanningPoker.Services.Session.SessionLifecycleService
{
    public interface ISessionLifecycleService
    {
        public Task<CreateSessionResponse> CreateSessionAsync(
            CreateSessionRequest request, Guid userId);

        public Task<CreateGuestSessionResponse> CreateGuestSessionAsync(
            CreateGuestSessionRequest request);

        public Task<JoinSessionResponse> JoinAsGuestAsync(
            string inviteCode,
            JoinSessionRequest request,
            Guid? userId = null,
            Guid? participantIdFromToken = null);

        public Task<JoinSessionUserResponse> JoinAsUserAsync(
            string inviteCode, Guid userId);

        public Task StartSessionAsync(Guid sessionId, Guid userId);

        public Task NextTaskAsync(
            Guid sessionId, Guid userId, decimal? finalStoryPoints);

        public Task RemoveParticipantAsync(
            Guid sessionId, Guid participantId, Guid requesterId);

        public Task LeaveSessionAsync(Guid sessionId, Guid participantId);
    }
}
