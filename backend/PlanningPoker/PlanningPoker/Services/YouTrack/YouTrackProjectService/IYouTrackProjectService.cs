using PlanningPoker.Contracts.YouTrack;

namespace PlanningPoker.Services.YouTrack.YouTrackProjectService
{
    public interface IYouTrackProjectService
    {
        Task<YouTrackProjectDto[]> GetYouTrackProjectIdAsync(YouTrackConnectionOwner owner);
        Task SetSelectedProjectIdAsync(YouTrackConnectionOwner owner, string projectId);
    }
}
