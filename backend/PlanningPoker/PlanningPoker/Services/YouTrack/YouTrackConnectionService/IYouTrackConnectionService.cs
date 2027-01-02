using PlanningPoker.Contracts.YouTrack;

namespace PlanningPoker.Services.YouTrack.YouTrackConnectionService
{
    public interface IYouTrackConnectionService
    {
        Task<ConnectYouTrackRespose> ConnectYouTrack(
            ConnectYouTrackRequest request,
            YouTrackConnectionOwner owner);

        Task<YouTrackUser?> GetCurrentUserAsync(YouTrackConnectionOwner owner);
    }
}
