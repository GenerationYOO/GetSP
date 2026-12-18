namespace PlanningPoker.Contracts.Sessions;

public class CreateGuestSessionResponse
{
    public Guid SessionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string InviteCode { get; set; } = string.Empty;
    public string InviteLink { get; set; } = string.Empty;
    public string QrCodeBase64 { get; set; } = string.Empty;
    public Guid ParticipantId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
}