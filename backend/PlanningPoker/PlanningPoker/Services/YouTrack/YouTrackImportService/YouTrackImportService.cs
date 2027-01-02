using DocumentFormat.OpenXml.Bibliography;
using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Models;
using PlanningPoker.Services.Import;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PlanningPoker.Services.YouTrack.YouTrackImportService
{
    public class YouTrackImportService : IYouTrackImportService
    {
        private readonly IYouTrackConnectionStorage youTrackConnectionStorage;
        private readonly IHttpClientFactory httpClientFactory;

        public YouTrackImportService(
            IYouTrackConnectionStorage youTrackConnectionStorage,
            IHttpClientFactory httpClientFactory)
        {
            this.youTrackConnectionStorage = youTrackConnectionStorage;
            this.httpClientFactory = httpClientFactory;
        }

        public async Task<ImportResult> ImportYouTrackIssuesAsync(
            YouTrackConnectionOwner owner, string[] issueIds)
        {
            var context = await youTrackConnectionStorage.GetAsync(owner);
            if (context == null)
            {
                throw new YouTrackConnectionException(
                    YouTrackConnectionError.ConnectionNotFound,
                    "Соединение с YouTrack не найдено.");
            }
            var projectId = context.ProjectId;
            var tasks = await ImportCurrentTaskFromYouTrack(context, projectId, issueIds);

            return new ImportResult
            {
                Tasks = tasks,
                Warnings = new List<string>()
            };
        }

        private async Task<List<ImportedTaskDto>> ImportCurrentTaskFromYouTrack(
            YouTrackConnectionContext context, string projectId, string[] issueIds)
        {
            var tasks = new List<ImportedTaskDto>();
            
            foreach(var issueId in issueIds)
            {
                var url =
                    $"{context.BaseUrl.TrimEnd('/')}/api/issues/{issueId}" +
                    $"?fields=id,idReadable,summary,description," +
                    $"project(name,shortName)," +
                    $"reporter(fullName,login)," +
                    $"created,updated,votes," +
                    $"tags(name)," +
                    $"customFields(name,$type,value(name,login,fullName,isResolved))";

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.PermanentToken);

                using var httpClient = httpClientFactory.CreateClient("YouTrackClient");
                using var response = await httpClient.SendAsync(request);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    throw new YouTrackConnectionException(
                        YouTrackConnectionError.InvalidToken,
                        "Неверный Permanent Token.");
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    throw new YouTrackConnectionException(
                        YouTrackConnectionError.AccessDenied,
                        "Недостаточно прав для подключения.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    throw new YouTrackConnectionException(
                        YouTrackConnectionError.YouTrackUnavailable,
                        $"Ошибка при получении задачи {issueId} из YouTrack. Статус код: {response.StatusCode}");
                }

                var responseIssue = await response.Content.ReadFromJsonAsync<YouTrackIssueResponseDto>();
                if (responseIssue == null)
                {
                    throw new YouTrackConnectionException(
                        YouTrackConnectionError.YouTrackUnavailable,
                        $"Ошибка при получении задачи {issueId} из YouTrack. Пустой ответ.");
                }

                tasks.Add(MapYouTrackTaskToImportedTaskDto(responseIssue, tasks.Count + 1));
            }
            return tasks; ;

        }

        private ImportedTaskDto MapYouTrackTaskToImportedTaskDto(
            YouTrackIssueResponseDto issue,
            int order)
        {
            var stateField = GetCustomField(issue, "State");
            var stateValue = stateField?.Value;

            return new ImportedTaskDto
            {
                ExternalId = issue.IdReadable,
                Title = issue.Name,

                Project = issue.Project?.Name,

                Tags = issue.Tags
                    .Select(tag => tag.Name)
                    .ToList(),

                Reporter = issue.Reporter?.FullName ?? issue.Reporter?.Login,

                CreatedAtSource = ConvertTimestamp(issue.Created),
                UpdatedAtSource = ConvertTimestamp(issue.Updated),

                IsCompleted = stateValue.HasValue
                    ? GetBooleanProperty(stateValue.Value, "isResolved")
                    : false,

                Priority = MapPriority(GetCustomFieldText(issue, "Priority")),

                Type = GetCustomFieldText(issue, "Type"),
                State = GetCustomFieldText(issue, "State"),
                Assignee = GetCustomFieldText(issue, "Assignee"),

                OriginalEstimation = GetCustomFieldText(issue, "Original Estimation"),

                StoryPoints = GetCustomFieldInt(issue, "Story Points"),

                Sprints = GetCustomFieldText(issue, "Sprints"),

                IdealDays = GetCustomFieldText(issue, "Ideal Days"),

                Description = issue.Description,

                Votes = issue.Votes,

                Order = order
            };
        }

        private string? GetCustomFieldText(
            YouTrackIssueResponseDto issue,
            string fieldName)
        {
            var field = GetCustomField(issue, fieldName);

            if (field == null || field.Value.ValueKind == JsonValueKind.Null)
                return null;

            var value = field.Value;

            if (value.ValueKind == JsonValueKind.Object)
            {
                if (value.TryGetProperty("name", out var name))
                    return name.GetString();

                if (value.TryGetProperty("fullName", out var fullName))
                    return fullName.GetString();

                if (value.TryGetProperty("login", out var login))
                    return login.GetString();

                if (value.TryGetProperty("presentation", out var presentation))
                    return presentation.GetString();
            }

            if (value.ValueKind == JsonValueKind.Array)
            {
                var values = value.EnumerateArray()
                    .Select(item =>
                    {
                        if (item.ValueKind == JsonValueKind.Object &&
                            item.TryGetProperty("name", out var name))
                            return name.GetString();

                        return item.ValueKind == JsonValueKind.String
                            ? item.GetString()
                            : null;
                    })
                    .Where(item => !string.IsNullOrWhiteSpace(item));

                return string.Join(", ", values);
            }

            return value.ValueKind switch
            {
                JsonValueKind.String => value.GetString(),
                JsonValueKind.Number => value.ToString(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => null
            };
        }

        private int? GetCustomFieldInt(
            YouTrackIssueResponseDto issue,
            string fieldName)
        {
            var field = GetCustomField(issue, fieldName);

            if (field == null)
                return null;

            var value = field.Value;

            if (value.ValueKind == JsonValueKind.Number &&
                value.TryGetInt32(out var number))
            {
                return number;
            }

            if (value.ValueKind == JsonValueKind.Object &&
                value.TryGetProperty("minutes", out var minutes) &&
                minutes.TryGetInt32(out number))
            {
                return number;
            }

            if (value.ValueKind == JsonValueKind.Object &&
                value.TryGetProperty("value", out var nestedValue) &&
                nestedValue.TryGetInt32(out number))
            {
                return number;
            }

            return null;
        }

        private bool GetBooleanProperty(
            JsonElement value,
            string propertyName)
        {
            return value.ValueKind == JsonValueKind.Object &&
                   value.TryGetProperty(propertyName, out var property) &&
                   property.ValueKind == JsonValueKind.True;
        }

        private DateTime? ConvertTimestamp(long? timestamp)
        {
            if (timestamp == null)
                return null;

            return DateTimeOffset
                .FromUnixTimeMilliseconds(timestamp.Value)
                .UtcDateTime;
        }

        private TaskPriority MapPriority(string? priority)
        {
            if (string.IsNullOrWhiteSpace(priority)) return TaskPriority.Normal;

            switch (priority.Trim())
            {
                case "Обычная": return TaskPriority.Normal;
                case "Неотложная": return TaskPriority.Urgent;
                case "Критическая": return TaskPriority.Critical;
                case "Серьезная": return TaskPriority.Major;
                case "Незначительная": return TaskPriority.Minor;
                default:
                    return TaskPriority.Normal;
            }
        }

        private YouTrackCustomFieldResponseDto? GetCustomField(
            YouTrackIssueResponseDto issue,
            string fieldName)
        {
            return issue.CustomFields.FirstOrDefault(field =>
                field.Name.Equals(
                    fieldName,
                    StringComparison.OrdinalIgnoreCase));
        }
    }
}
