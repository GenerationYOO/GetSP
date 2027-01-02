namespace PlanningPoker.Exceptions.YouTrack
{
    public class YouTrackConnectionException : Exception
    {
        public YouTrackConnectionError Error { get; }
        public YouTrackConnectionException(YouTrackConnectionError error, string message) : base(message)
        {
            Error = error;
        }
    }
}
