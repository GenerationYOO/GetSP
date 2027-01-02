using Moq;
using NUnit.Framework;
using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Services.YouTrack.YouTrackConnectionService;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using System.Net;
using System.Text;

namespace PlanningPoker.Tests.Services.YouTrack
{
    [TestFixture]
    public class YouTrackConnectionTest
    {
        [Test]
        public async Task ConnectYouTrack_ShouldSaveContextAndReturnUser()
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"id\":\"u1\",\"login\":\"john\",\"name\":\"John\",\"email\":\"john@example.com\"}", Encoding.UTF8, "application/json")
            });
            var service = CreateService(storage.Object, handler);
            var request = new ConnectYouTrackRequest
            {
                SessionName = "Demo",
                BaseUrl = "https://youtrack.example/",
                PermanentToken = "perm-token"
            };

            var result = await service.ConnectYouTrack(request, owner);

            Assert.That(result.Connected, Is.True);
            Assert.That(result.YouTrackUser.Login, Is.EqualTo("john"));
            Assert.That(result.YouTrackUrl, Is.EqualTo("https://youtrack.example/"));
            storage.Verify(x => x.SaveAsync(It.Is<YouTrackConnectionContext>(c =>
                c.SessionName == "Demo" && c.PermanentToken == "perm-token" && c.ConnectionOwner == owner)), Times.Once);
        }

        [Test]
        public async Task ConnectYouTrack_ShouldMapUnauthorizedResponse()
        {
            var storage = new Mock<IYouTrackConnectionStorage>();
            var service = CreateService(storage.Object, new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.Unauthorized)));
            var request = new ConnectYouTrackRequest
            {
                SessionName = "Demo", BaseUrl = "https://youtrack.example", PermanentToken = "bad"
            };

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.ConnectYouTrack(request, CreateOwner()));

            Assert.That(exception!.Error, Is.EqualTo(YouTrackConnectionError.InvalidToken));
        }

        [Test]
        public async Task GetCurrentUserAsync_ShouldReturnNull_WhenConnectionIsMissing()
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync((YouTrackConnectionContext?)null);
            var service = CreateService(storage.Object, new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)));

            var result = await service.GetCurrentUserAsync(owner);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetCurrentUserAsync_ShouldReturnUser_WhenConnectionExists()
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(CreateContext(owner));
            var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"id\":\"u1\",\"login\":\"john\",\"name\":\"John\"}", Encoding.UTF8, "application/json")
            });
            var service = CreateService(storage.Object, handler);

            var result = await service.GetCurrentUserAsync(owner);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Login, Is.EqualTo("john"));
        }

        [Test]
        public async Task ConnectYouTrack_ShouldMapTaskCancellationToTimeout()
        {
            var storage = new Mock<IYouTrackConnectionStorage>();
            var handler = new ThrowingHttpMessageHandler(new TaskCanceledException());
            var service = CreateService(storage.Object, handler);

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.ConnectYouTrack(new ConnectYouTrackRequest
                {
                    SessionName = "Demo", BaseUrl = "https://youtrack.example", PermanentToken = "token"
                }, CreateOwner()));

            Assert.That(exception!.Error, Is.EqualTo(YouTrackConnectionError.Timeout));
        }

        private static YouTrackConnectionService CreateService(IYouTrackConnectionStorage storage, HttpMessageHandler handler)
        {
            var httpClient = new HttpClient(handler);
            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(x => x.CreateClient("YouTrackClient")).Returns(httpClient);
            return new YouTrackConnectionService(factory.Object, storage);
        }

        private static YouTrackConnectionOwner CreateOwner() => new()
        {
            OwnerId = Guid.NewGuid(),
            OwnerType = YouTrackConnectionOwnerType.User
        };

        private static YouTrackConnectionContext CreateContext(YouTrackConnectionOwner owner) => new()
        {
            ConnectionId = Guid.NewGuid(), SessionName = "Session",
            BaseUrl = "https://youtrack.example", PermanentToken = "token",
            ConnectionOwner = owner, ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            private readonly HttpResponseMessage response;
            public StubHttpMessageHandler(HttpResponseMessage response) => this.response = response;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(response);
        }

        private sealed class ThrowingHttpMessageHandler : HttpMessageHandler
        {
            private readonly Exception exception;
            public ThrowingHttpMessageHandler(Exception exception) => this.exception = exception;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromException<HttpResponseMessage>(exception);
        }
    }
}
