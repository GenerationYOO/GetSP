using PlanningPoker.Contracts.YouTrack;

namespace PlanningPoker.Services.YouTrack.YouTrackConnectionStorage
{
    public interface IYouTrackConnectionStorage
    {
        Task SaveAsync(YouTrackConnectionContext context);

        Task<YouTrackConnectionContext?> GetAsync(YouTrackConnectionOwner owner);

        Task DeleteAsync(YouTrackConnectionOwner owner);
    }
}
