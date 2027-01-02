using QRCoder;

namespace PlanningPoker.Services.Session.InviteLinkService
{
    public class InviteLinkService : IInviteLinkService
    {
        private readonly IConfiguration configuration;

        public InviteLinkService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public (string InviteLink, string QrCodeBase64) Generate(string inviteCode)
        {
            var frontendUrl = configuration["FrontendUrl"] ?? "http://localhost:5173";
            var inviteLink = $"{frontendUrl}/join/{inviteCode}";

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(inviteLink, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            var qrCodeBytes = qrCode.GetGraphic(
                pixelsPerModule: 20,
                darkColorRgba: new byte[] { 0, 0, 0, 255 },
                lightColorRgba: new byte[] { 255, 255, 255, 0 },
                drawQuietZones: false
            );
            var base64 = Convert.ToBase64String(qrCodeBytes);

            return (inviteLink, base64);
        }
    }
}
