namespace PlanningPoker.Contracts.YouTrack
{
    public class ConnectYouTrackRequest
    {
        public string SessionName { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public string PermanentToken { get; set; } = string.Empty;
    }
}
