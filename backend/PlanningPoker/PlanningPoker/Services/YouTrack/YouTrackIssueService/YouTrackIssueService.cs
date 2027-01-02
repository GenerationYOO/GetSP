using DocumentFormat.OpenXml.Wordprocessing;
using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PlanningPoker.Services.YouTrack.YouTrackIssueService
{
    public class YouTrackIssueService : IYouTrackIssueService
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IYouTrackConnectionStorage youTrackConnectionStorage;

        public YouTrackIssueService(
            IHttpClientFactory httpClientFactory,
            IYouTrackConnectionStorage youTrackConnectionStorage)
        {
            this.httpClientFactory = httpClientFactory;
            this.youTrackConnectionStorage = youTrackConnectionStorage;
        }

        public async Task<YouTrackIssueDto[]> GetYouTrackIssuesAsync(YouTrackConnectionOwner owner, string projectId)
        {
            var context = await youTrackConnectionStorage.GetAsync(owner);

            if (context == null)
            {
                throw new YouTrackConnectionException(
                    YouTrackConnectionError.ConnectionNotFound,
                    "Соединение с YouTrack не найдено.");
            }

            try
            {
                var issues = await GetIssuesFromYouTrack(
                    httpClientFactory.CreateClient("YouTrackClient"),
                    context,
                    projectId);
                return issues;
            }
            catch (YouTrackConnectionException)
            {
                throw;
            }
            catch (TaskCanceledException)
            {
                throw new YouTrackConnectionException(
                    YouTrackConnectionError.Timeout,
                    "Превышено время ожидания ответа от YouTrack.");
            }
            catch (HttpRequestException)
            {
                throw new YouTrackConnectionException(
                    YouTrackConnectionError.YouTrackUnavailable,
                    "YouTrack недоступен.");
            }
        }

        private async Task<YouTrackIssueDto[]> GetIssuesFromYouTrack(
            HttpClient httpClient, YouTrackConnectionContext context, string projectId)
        {
            const int pageSize = 100;
            var skip = 0;

            var issues = new List<YouTrackIssueDto>();
            while (true)
            {
                var url =
                    $"{context.BaseUrl.TrimEnd('/')}/api/admin/projects/{Uri.EscapeDataString(projectId)}/issues" +
                    $"?fields=id,idReadable,summary,description,tags(name),customFields(name,value(name))" +
                    $"&$top={pageSize}&$skip={skip}";

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.PermanentToken);

                var response = await httpClient.SendAsync(request);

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
                        "Не удалось получить ответ от YouTrack.");
                }
                var responseIssues =
                    await response.Content.ReadFromJsonAsync<YouTrackIssueResponseDto[]>();

                if (responseIssues == null || responseIssues.Length == 0)
                    break;

                foreach (var issue in responseIssues)
                {
                    issues.Add(MapToYouTrackIssueDto(issue));
                }

                if (responseIssues.Length < pageSize)
                    break;

                skip += pageSize;
            }

            context.ImportedTasks = issues;
            await youTrackConnectionStorage.SaveAsync(context);

            return issues.ToArray();
        }

        private YouTrackIssueDto MapToYouTrackIssueDto(YouTrackIssueResponseDto issue)
        {
            var priorityField = issue.CustomFields
                .FirstOrDefault(field =>
                    field.Name.Equals("Priority", StringComparison.OrdinalIgnoreCase));

            var priority = priorityField?.Value.ValueKind == JsonValueKind.Object
                ? priorityField.Value.GetProperty("name").GetString()
                : null;

            return new YouTrackIssueDto
            {
                Id = issue.Id,
                IdReadable = issue.IdReadable,
                Name = issue.Name,
                Description = issue.Description,
                Tags = issue.Tags
                    .Select(tag => tag.Name)
                    .ToList(),
                Priority = priority ?? "Не указан"
            };
        }
    }
}
