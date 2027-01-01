namespace PlanningPoker.Contracts.Sessions;

public class LobbyDto
{
    public Guid SessionId { get; set; }
    public string SessionName { get; set; } = string.Empty;
    public string JoinCode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int ParticipantsCount { get; set; }
    public List<LobbyParticipantDto> Participants { get; set; } = new();
    public string InviteLink { get; set; } = string.Empty;
    public string QrCodeBase64 { get; set; } = string.Empty;
    public string DeckType { get; set; } = string.Empty;
}