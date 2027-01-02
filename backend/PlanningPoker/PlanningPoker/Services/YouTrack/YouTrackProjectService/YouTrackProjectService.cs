using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using System.Net;
using System.Net.Http.Headers;

namespace PlanningPoker.Services.YouTrack.YouTrackProjectService
{
    public class YouTrackProjectService : IYouTrackProjectService
    {
        private readonly IYouTrackConnectionStorage youTrackConnectionStorage;
        private readonly IHttpClientFactory httpClientFactory;

        public YouTrackProjectService(
            IYouTrackConnectionStorage youTrackConnectionStorage,
            IHttpClientFactory httpClientFactory)
        {
            this.youTrackConnectionStorage = youTrackConnectionStorage;
            this.httpClientFactory = httpClientFactory;
        }

        public async Task<YouTrackProjectDto[]> GetYouTrackProjectIdAsync(YouTrackConnectionOwner owner)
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
                var projects = await GetProjectFromYouTrack(
                    httpClientFactory.CreateClient("YouTrackClient"),
                    context);
                return projects;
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
        }

        public async Task SetSelectedProjectIdAsync(YouTrackConnectionOwner owner, string projectId)
        {
            var context = await youTrackConnectionStorage.GetAsync(owner);
            if (context == null)
            {
                throw new YouTrackConnectionException(
                    YouTrackConnectionError.ConnectionNotFound,
                    "Соединение с YouTrack не найдено.");
            }

            context.ProjectId = projectId;
            await youTrackConnectionStorage.SaveAsync(context);
        }

        private async Task<YouTrackProjectDto[]> GetProjectFromYouTrack(
            HttpClient httpClient, YouTrackConnectionContext context)
        {
            var url = $"{context.BaseUrl.TrimEnd('/')}/api/admin/projects?fields=id,name,shortName";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.PermanentToken);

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
                    "Не удалось получить ответ от YouTrack.");
            }

            var content = await response.Content.ReadAsStringAsync();

            var projects = System.Text.Json.JsonSerializer.Deserialize<YouTrackProjectDto[]>(content);

            return projects;
        }
    }
}
