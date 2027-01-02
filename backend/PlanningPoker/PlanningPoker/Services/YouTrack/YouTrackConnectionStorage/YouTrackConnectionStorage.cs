using Microsoft.Extensions.Caching.Memory;
using PlanningPoker.Contracts.YouTrack;

namespace PlanningPoker.Services.YouTrack.YouTrackConnectionStorage
{
    public class YouTrackConnectionStorage : IYouTrackConnectionStorage
    {
        private readonly IMemoryCache cache;

        public YouTrackConnectionStorage(IMemoryCache cache)
        {
            this.cache = cache;
        }

        public Task SaveAsync(YouTrackConnectionContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(context.ConnectionOwner);

            cache.Set(GetCacheKey(context.ConnectionOwner), context, context.ExpiresAt);
            return Task.CompletedTask;
        }

        public Task<YouTrackConnectionContext?> GetAsync(YouTrackConnectionOwner owner)
        {
            ArgumentNullException.ThrowIfNull(owner);
            cache.TryGetValue(GetCacheKey(owner), out YouTrackConnectionContext? context);
            return Task.FromResult(context);
        }

        public Task DeleteAsync(YouTrackConnectionOwner owner)
        {
            ArgumentNullException.ThrowIfNull(owner);
            cache.Remove(GetCacheKey(owner));
            return Task.CompletedTask;
        }

        private static string GetCacheKey(YouTrackConnectionOwner owner) =>
            $"YouTrackConnection:{owner.OwnerType}:{owner.OwnerId}";
    }
}
