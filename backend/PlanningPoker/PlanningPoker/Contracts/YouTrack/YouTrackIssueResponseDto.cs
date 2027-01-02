using System.Text.Json;
using System.Text.Json.Serialization;

namespace PlanningPoker.Contracts.YouTrack
{
    public class YouTrackIssueResponseDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = null!;

        [JsonPropertyName("idReadable")]
        public string IdReadable { get; set; } = null!;

        [JsonPropertyName("summary")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("project")]
        public YouTrackProjectResponseDto? Project { get; set; }

        [JsonPropertyName("reporter")]
        public YouTrackUserResponseDto? Reporter { get; set; }

        [JsonPropertyName("created")]
        public long? Created { get; set; }

        [JsonPropertyName("updated")]
        public long? Updated { get; set; }

        [JsonPropertyName("votes")]
        public int? Votes { get; set; }

        [JsonPropertyName("tags")]
        public List<YouTrackTagResponseDto> Tags { get; set; } = new();

        [JsonPropertyName("customFields")]
        public List<YouTrackCustomFieldResponseDto> CustomFields { get; set; } = new();
    }

    public class YouTrackProjectResponseDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("shortName")]
        public string ShortName { get; set; } = null!;
    }

    public class YouTrackUserResponseDto
    {
        [JsonPropertyName("fullName")]
        public string? FullName { get; set; }

        [JsonPropertyName("login")]
        public string? Login { get; set; }
    }

    public class YouTrackTagResponseDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;
    }

    public class YouTrackCustomFieldResponseDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("$type")]
        public string? Type { get; set; }

        [JsonPropertyName("value")]
        public JsonElement Value { get; set; }
    }
}