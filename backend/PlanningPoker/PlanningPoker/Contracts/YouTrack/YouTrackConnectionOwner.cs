namespace PlanningPoker.Contracts.YouTrack
{
    public class YouTrackConnectionOwner
    {
        public Guid OwnerId { get; set; }

        public YouTrackConnectionOwnerType OwnerType { get; set; }
    }

    public enum YouTrackConnectionOwnerType
    {
        User,
        Guest
    }
}
