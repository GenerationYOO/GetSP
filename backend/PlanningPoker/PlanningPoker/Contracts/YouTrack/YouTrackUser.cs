using System.Text.Json.Serialization;

namespace PlanningPoker.Contracts.YouTrack
{
    public class YouTrackUser
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("login")]
        public string Login { get; set; } = "";

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("email")]
        public string? Email { get; set; }
    }
}
