using System.Text.Json.Serialization;

namespace PlanningPoker.Contracts.YouTrack
{
    public class YouTrackProjectDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("shortName")]
        public string? ShortName { get; set; }
    }
}
