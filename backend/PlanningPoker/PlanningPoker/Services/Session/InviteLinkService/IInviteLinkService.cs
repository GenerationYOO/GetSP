namespace PlanningPoker.Services.Session.InviteLinkService
{
    public interface IInviteLinkService
    {
        (string InviteLink, string QrCodeBase64) Generate(string inviteCode);
    }
}
