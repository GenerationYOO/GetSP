using PlanningPoker.Contracts.YouTrack;

namespace PlanningPoker.Services.YouTrack.YouTrackImportService
{
    public interface IYouTrackImportService
    {
        Task<ImportResult> ImportYouTrackIssuesAsync(YouTrackConnectionOwner owner, string[] issueIds);
    }
}
