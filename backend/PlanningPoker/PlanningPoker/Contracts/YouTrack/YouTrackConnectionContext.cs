using PlanningPoker.Services;

namespace PlanningPoker.Contracts.YouTrack
{
    public class YouTrackConnectionContext
    {
        public Guid ConnectionId { get; set; }
        public string SessionName { get; set; } = null!;

        public string BaseUrl { get; set; } = null!;

        public string PermanentToken { get; set; } = null!;

        public YouTrackConnectionOwner ConnectionOwner { get; set; }

        public DateTime ExpiresAt { get; set; }

        public string ProjectId { get; set; } = null;

        public List<YouTrackIssueDto>? ImportedTasks { get; set; }

    }

}
