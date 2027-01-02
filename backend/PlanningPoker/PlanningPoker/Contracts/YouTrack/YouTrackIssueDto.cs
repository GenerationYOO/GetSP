namespace PlanningPoker.Contracts.YouTrack
{
    public class YouTrackIssueDto
    {
        public string Id { get; set; } = null!;
        public string IdReadable { get; set; } = null!;
        public string Name { get; set; } = null!;
        public List<string> Tags { get; set; } = new List<string>();
        public string? Description { get; set; }
        public string Priority { get; set; } = null!;
    }
}
