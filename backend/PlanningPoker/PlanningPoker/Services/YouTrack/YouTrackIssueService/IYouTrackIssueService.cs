using PlanningPoker.Contracts.YouTrack;

namespace PlanningPoker.Services.YouTrack.YouTrackIssueService
{
    public interface IYouTrackIssueService
    {
        Task<YouTrackIssueDto[]> GetYouTrackIssuesAsync(YouTrackConnectionOwner owner, string projectId);
    }
}
