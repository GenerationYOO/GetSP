using Microsoft.Extensions.Caching.Memory;
using NUnit.Framework;
using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;

namespace PlanningPoker.Tests.Services.YouTrack
{
    [TestFixture]
    public class YouTrackConnectionStorageTest
    {
        private MemoryCache cache;
        private YouTrackConnectionStorage storage;

        [SetUp]
        public void SetUp()
        {
            cache = new MemoryCache(new MemoryCacheOptions());
            storage = new YouTrackConnectionStorage(cache);
        }

        [TearDown]
        public void TearDown()
        {
            cache.Dispose();
        }

        [Test]
        public async Task SaveAndGet_ShouldStoreConnectionByOwner()
        {
            var owner = CreateOwner();
            var context = CreateContext(owner);

            await storage.SaveAsync(context);
            var saved = await storage.GetAsync(owner);

            Assert.That(saved, Is.SameAs(context));
        }

        [Test]
        public async Task GetAsync_ShouldReturnNull_WhenConnectionDoesNotExist()
        {
            var result = await storage.GetAsync(CreateOwner());

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task DeleteAsync_ShouldRemoveConnection()
        {
            var owner = CreateOwner();
            await storage.SaveAsync(CreateContext(owner));

            await storage.DeleteAsync(owner);

            Assert.That(await storage.GetAsync(owner), Is.Null);
        }

        [Test]
        public void SaveAsync_ShouldThrow_WhenConnectionOwnerIsNull()
        {
            var context = CreateContext(CreateOwner());
            context.ConnectionOwner = null!;

            Assert.ThrowsAsync<ArgumentNullException>(async () => await storage.SaveAsync(context));
        }

        private static YouTrackConnectionOwner CreateOwner()
        {
            return new YouTrackConnectionOwner
            {
                OwnerId = Guid.NewGuid(),
                OwnerType = YouTrackConnectionOwnerType.User
            };
        }

        private static YouTrackConnectionContext CreateContext(YouTrackConnectionOwner owner)
        {
            return new YouTrackConnectionContext
            {
                ConnectionId = Guid.NewGuid(),
                SessionName = "Session",
                BaseUrl = "https://youtrack.example",
                PermanentToken = "perm-token",
                ConnectionOwner = owner,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
        }
    }
}
