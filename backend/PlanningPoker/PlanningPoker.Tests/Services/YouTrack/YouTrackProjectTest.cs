using Moq;
using NUnit.Framework;
using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using PlanningPoker.Services.YouTrack.YouTrackProjectService;
using System.Net;
using System.Text;

namespace PlanningPoker.Tests.Services.YouTrack
{
    [TestFixture]
    public class YouTrackProjectTest
    {
        [Test]
        public async Task GetYouTrackProjectIdAsync_ShouldReturnProjects_WhenResponseIsSuccessful()
        {
            var owner = CreateOwner();
            var context = CreateContext(owner);
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(context);

            var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[{\"id\":\"0-1\",\"name\":\"Demo\",\"shortName\":\"DM\"}]", Encoding.UTF8, "application/json")
            });
            var service = CreateService(storage.Object, handler);

            var result = await service.GetYouTrackProjectIdAsync(owner);

            Assert.That(result, Has.Length.EqualTo(1));
            Assert.That(result[0].Id, Is.EqualTo("0-1"));
            Assert.That(result[0].Name, Is.EqualTo("Demo"));
            Assert.That(handler.LastRequest!.RequestUri!.ToString(), Is.EqualTo("https://youtrack.example/api/admin/projects?fields=id,name,shortName"));
        }

        [Test]
        public async Task GetYouTrackProjectIdAsync_ShouldThrowConnectionNotFound_WhenContextIsMissing()
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync((YouTrackConnectionContext?)null);
            var service = CreateService(storage.Object, new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)));

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.GetYouTrackProjectIdAsync(owner));

            Assert.That(exception!.Error, Is.EqualTo(YouTrackConnectionError.ConnectionNotFound));
        }

        [TestCase(HttpStatusCode.Unauthorized, YouTrackConnectionError.InvalidToken)]
        [TestCase(HttpStatusCode.Forbidden, YouTrackConnectionError.AccessDenied)]
        [TestCase(HttpStatusCode.InternalServerError, YouTrackConnectionError.YouTrackUnavailable)]
        public async Task GetYouTrackProjectIdAsync_ShouldMapHttpErrors(HttpStatusCode status, YouTrackConnectionError expectedError)
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(CreateContext(owner));
            var service = CreateService(storage.Object, new StubHttpMessageHandler(new HttpResponseMessage(status)));

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.GetYouTrackProjectIdAsync(owner));

            Assert.That(exception!.Error, Is.EqualTo(expectedError));
        }

        [Test]
        public async Task SetSelectedProjectIdAsync_ShouldUpdateAndSaveContext()
        {
            var owner = CreateOwner();
            var context = CreateContext(owner);
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(context);
            var service = CreateService(storage.Object, new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)));

            await service.SetSelectedProjectIdAsync(owner, "0-7");

            Assert.That(context.ProjectId, Is.EqualTo("0-7"));
            storage.Verify(x => x.SaveAsync(context), Times.Once);
        }

        private static YouTrackProjectService CreateService(IYouTrackConnectionStorage storage, StubHttpMessageHandler handler)
        {
            var httpClient = new HttpClient(handler);
            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(x => x.CreateClient("YouTrackClient")).Returns(httpClient);
            return new YouTrackProjectService(storage, factory.Object);
        }

        private static YouTrackConnectionOwner CreateOwner() => new()
        {
            OwnerId = Guid.NewGuid(),
            OwnerType = YouTrackConnectionOwnerType.User
        };

        private static YouTrackConnectionContext CreateContext(YouTrackConnectionOwner owner) => new()
        {
            ConnectionId = Guid.NewGuid(),
            SessionName = "Session",
            BaseUrl = "https://youtrack.example/",
            PermanentToken = "perm-token",
            ConnectionOwner = owner,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            private readonly HttpResponseMessage response;

            public StubHttpMessageHandler(HttpResponseMessage response)
            {
                this.response = response;
            }

            public HttpRequestMessage? LastRequest { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                return Task.FromResult(response);
            }
        }
    }
}
