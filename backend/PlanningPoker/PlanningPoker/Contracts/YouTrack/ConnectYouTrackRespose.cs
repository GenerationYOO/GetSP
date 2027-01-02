namespace PlanningPoker.Contracts.YouTrack
{
    public class ConnectYouTrackRespose
    {
        public string ConnectionId { get; set; } = string.Empty;
        public bool Connected { get; set; } = false;
        public string YouTrackUrl { get; set; } = string.Empty;
        public YouTrackUser YouTrackUser { get; set; } = new YouTrackUser();
        public DateTime ExpiresAt { get; set; } = DateTime.MinValue;
    }
}
