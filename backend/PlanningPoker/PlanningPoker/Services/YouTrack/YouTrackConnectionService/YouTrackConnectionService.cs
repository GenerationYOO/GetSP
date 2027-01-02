using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PlanningPoker.Services.YouTrack.YouTrackConnectionService
{
    public class YouTrackConnectionService : IYouTrackConnectionService
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IYouTrackConnectionStorage connectionStorage;

        public YouTrackConnectionService(IHttpClientFactory httpClientFactory, IYouTrackConnectionStorage connectionStorage)
        {
            this.httpClientFactory = httpClientFactory;
            this.connectionStorage = connectionStorage;
        }

        public async Task<ConnectYouTrackRespose> ConnectYouTrack(
            ConnectYouTrackRequest request,
            YouTrackConnectionOwner owner)
        {
            try
            {
                var user = await GetTrackUser(
                    httpClientFactory.CreateClient("YouTrackClient"),
                    request.BaseUrl,
                    request.PermanentToken);

                var expiresAt = DateTime.UtcNow.AddMinutes(30);
                var context = new YouTrackConnectionContext
                {
                    ConnectionId = Guid.NewGuid(),
                    SessionName = request.SessionName,
                    BaseUrl = request.BaseUrl,
                    PermanentToken = request.PermanentToken,
                    ConnectionOwner = owner,
                    ExpiresAt = expiresAt
                };

                await connectionStorage.SaveAsync(context);

                return new ConnectYouTrackRespose
                {
                    ConnectionId = context.ConnectionId.ToString(),
                    Connected = true,
                    YouTrackUser = user,
                    YouTrackUrl = request.BaseUrl,
                    ExpiresAt = expiresAt
                };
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

        public async Task<YouTrackUser?> GetCurrentUserAsync(YouTrackConnectionOwner owner)
        {
            var context = await connectionStorage.GetAsync(owner);
            if (context == null)
                return null;

            try
            {
                return await GetTrackUser(
                    httpClientFactory.CreateClient("YouTrackClient"),
                    context.BaseUrl,
                    context.PermanentToken);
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

        private static async Task<YouTrackUser> GetTrackUser(
            HttpClient httpClient,
            string baseUrl,
            string permanentToken)
        {
            var url = $"{baseUrl.TrimEnd('/')}/api/users/me?fields=id,login,name,email";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", permanentToken);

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

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<YouTrackUser>(json)
                ?? throw new YouTrackConnectionException(
                    YouTrackConnectionError.YouTrackUnavailable,
                    "YouTrack вернул некорректный ответ.");
        }
    }
}
