using Moq;
using NUnit.Framework;
using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using PlanningPoker.Services.YouTrack.YouTrackIssueService;
using System.Net;
using System.Text;

namespace PlanningPoker.Tests.Services.YouTrack
{
    [TestFixture]
    public class YouTrackIssueTest
    {
        [Test]
        public async Task GetYouTrackIssuesAsync_ShouldMapIssuesAndSaveImportedTasks()
        {
            var owner = CreateOwner();
            var context = CreateContext(owner);
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(context);

            var json = "[{\"id\":\"1-1\",\"idReadable\":\"PROJ-1\",\"summary\":\"Task\",\"description\":\"Description\",\"tags\":[{\"name\":\"backend\"}],\"customFields\":[{\"name\":\"Priority\",\"value\":{\"name\":\"Критическая\"}}]}]";
            var handler = new QueueHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            }, new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]", Encoding.UTF8, "application/json")
            });
            var service = CreateService(storage.Object, handler);

            var result = await service.GetYouTrackIssuesAsync(owner, "PROJ");

            Assert.That(result, Has.Length.EqualTo(1));
            Assert.That(result[0].IdReadable, Is.EqualTo("PROJ-1"));
            Assert.That(result[0].Priority, Is.EqualTo("Критическая"));
            Assert.That(result[0].Tags, Does.Contain("backend"));
            Assert.That(context.ImportedTasks, Has.Count.EqualTo(1));
            Assert.That(context.ImportedTasks![0].IdReadable, Is.EqualTo("PROJ-1"));
            storage.Verify(x => x.SaveAsync(context), Times.Once);
        }

        [Test]
        public async Task GetYouTrackIssuesAsync_ShouldThrowConnectionNotFound_WhenContextIsMissing()
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync((YouTrackConnectionContext?)null);
            var service = CreateService(storage.Object, new QueueHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)));

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.GetYouTrackIssuesAsync(owner, "PROJ"));

            Assert.That(exception!.Error, Is.EqualTo(YouTrackConnectionError.ConnectionNotFound));
        }

        [TestCase(HttpStatusCode.Unauthorized, YouTrackConnectionError.InvalidToken)]
        [TestCase(HttpStatusCode.Forbidden, YouTrackConnectionError.AccessDenied)]
        [TestCase(HttpStatusCode.BadGateway, YouTrackConnectionError.YouTrackUnavailable)]
        public async Task GetYouTrackIssuesAsync_ShouldMapHttpErrors(HttpStatusCode status, YouTrackConnectionError expectedError)
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(CreateContext(owner));
            var service = CreateService(storage.Object, new QueueHttpMessageHandler(new HttpResponseMessage(status)));

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.GetYouTrackIssuesAsync(owner, "PROJ"));

            Assert.That(exception!.Error, Is.EqualTo(expectedError));
        }

        [Test]
        public void GetYouTrackIssuesAsync_ShouldEscapeProjectIdInUrl()
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(CreateContext(owner));
            var handler = new QueueHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]", Encoding.UTF8, "application/json")
            });
            var service = CreateService(storage.Object, handler);

            service.GetYouTrackIssuesAsync(owner, "PROJ 1").GetAwaiter().GetResult();

            Assert.That(handler.LastRequest!.RequestUri!.AbsoluteUri, Does.Contain("PROJ%201/issues"));
        }

        private static YouTrackIssueService CreateService(IYouTrackConnectionStorage storage, HttpMessageHandler handler)
        {
            var httpClient = new HttpClient(handler);
            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(x => x.CreateClient("YouTrackClient")).Returns(httpClient);
            return new YouTrackIssueService(factory.Object, storage);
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

        private sealed class QueueHttpMessageHandler : HttpMessageHandler
        {
            private readonly Queue<HttpResponseMessage> responses;
            public QueueHttpMessageHandler(params HttpResponseMessage[] responses)
            {
                this.responses = new Queue<HttpResponseMessage>(responses);
            }

            public HttpRequestMessage? LastRequest { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                return Task.FromResult(responses.Dequeue());
            }
        }
    }
}
