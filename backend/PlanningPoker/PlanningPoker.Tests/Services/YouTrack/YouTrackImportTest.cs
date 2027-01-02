using Moq;
using NUnit.Framework;
using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Models;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using PlanningPoker.Services.YouTrack.YouTrackImportService;
using System.Net;
using System.Text;

namespace PlanningPoker.Tests.Services.YouTrack
{
    [TestFixture]
    public class YouTrackImportTest
    {
        [Test]
        public async Task ImportYouTrackIssuesAsync_ShouldMapImportedTask()
        {
            var owner = CreateOwner();
            var context = CreateContext(owner);
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(context);

            var json = "{\"id\":\"1-1\",\"idReadable\":\"PROJ-1\",\"summary\":\"Implement feature\",\"description\":\"Details\",\"project\":{\"name\":\"Project\",\"shortName\":\"PROJ\"},\"reporter\":{\"fullName\":\"John Doe\",\"login\":\"john\"},\"created\":1000,\"updated\":2000,\"votes\":5,\"tags\":[{\"name\":\"backend\"}],\"customFields\":[{\"name\":\"State\",\"value\":{\"name\":\"Done\",\"isResolved\":true}},{\"name\":\"Priority\",\"value\":{\"name\":\"Критическая\"}},{\"name\":\"Type\",\"value\":{\"name\":\"Task\"}},{\"name\":\"Assignee\",\"value\":{\"login\":\"alice\"}},{\"name\":\"Story Points\",\"value\":{\"value\":8}}]}";
            var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
            var service = CreateService(storage.Object, handler);

            var result = await service.ImportYouTrackIssuesAsync(owner, new[] { "1-1" });

            Assert.That(result.Tasks, Has.Count.EqualTo(1));
            var task = result.Tasks[0];
            Assert.That(task.ExternalId, Is.EqualTo("PROJ-1"));
            Assert.That(task.Title, Is.EqualTo("Implement feature"));
            Assert.That(task.Project, Is.EqualTo("Project"));
            Assert.That(task.Reporter, Is.EqualTo("John Doe"));
            Assert.That(task.IsCompleted, Is.True);
            Assert.That(task.Priority, Is.EqualTo(TaskPriority.Critical));
            Assert.That(task.State, Is.EqualTo("Done"));
            Assert.That(task.Assignee, Is.EqualTo("alice"));
            Assert.That(task.StoryPoints, Is.EqualTo(8));
            Assert.That(task.Votes, Is.EqualTo(5));
            Assert.That(task.Order, Is.EqualTo(1));
        }

        [Test]
        public async Task ImportYouTrackIssuesAsync_ShouldThrowConnectionNotFound_WhenContextIsMissing()
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync((YouTrackConnectionContext?)null);
            var service = CreateService(storage.Object, new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)));

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.ImportYouTrackIssuesAsync(owner, new[] { "1-1" }));

            Assert.That(exception!.Error, Is.EqualTo(YouTrackConnectionError.ConnectionNotFound));
        }

        [TestCase(HttpStatusCode.Unauthorized, YouTrackConnectionError.InvalidToken)]
        [TestCase(HttpStatusCode.Forbidden, YouTrackConnectionError.AccessDenied)]
        [TestCase(HttpStatusCode.InternalServerError, YouTrackConnectionError.YouTrackUnavailable)]
        public async Task ImportYouTrackIssuesAsync_ShouldMapHttpErrors(HttpStatusCode status, YouTrackConnectionError expectedError)
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(CreateContext(owner));
            var service = CreateService(storage.Object, new StubHttpMessageHandler(new HttpResponseMessage(status)));

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.ImportYouTrackIssuesAsync(owner, new[] { "1-1" }));

            Assert.That(exception!.Error, Is.EqualTo(expectedError));
        }

        [Test]
        public async Task ImportYouTrackIssuesAsync_ShouldThrowWhenYouTrackReturnsEmptyContent()
        {
            var owner = CreateOwner();
            var storage = new Mock<IYouTrackConnectionStorage>();
            storage.Setup(x => x.GetAsync(owner)).ReturnsAsync(CreateContext(owner));
            var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("null", Encoding.UTF8, "application/json")
            });
            var service = CreateService(storage.Object, handler);

            var exception = await Assert.ThrowsAsync<YouTrackConnectionException>(async () =>
                await service.ImportYouTrackIssuesAsync(owner, new[] { "1-1" }));

            Assert.That(exception!.Error, Is.EqualTo(YouTrackConnectionError.YouTrackUnavailable));
        }

        private static YouTrackImportService CreateService(IYouTrackConnectionStorage storage, HttpMessageHandler handler)
        {
            var httpClient = new HttpClient(handler);
            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(x => x.CreateClient("YouTrackClient")).Returns(httpClient);
            return new YouTrackImportService(storage, factory.Object);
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
            ProjectId = "PROJ", ConnectionOwner = owner,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            private readonly HttpResponseMessage response;
            public StubHttpMessageHandler(HttpResponseMessage response) => this.response = response;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(response);
        }
    }
}
