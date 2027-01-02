namespace PlanningPoker.Contracts.YouTrack
{
    public class SelectYouTrackProjectRequest
    {
        public string ProjectId { get; set; } = null!;
        public string Name { get; set; }
        public string ShortName { get; set; }
    }
}
