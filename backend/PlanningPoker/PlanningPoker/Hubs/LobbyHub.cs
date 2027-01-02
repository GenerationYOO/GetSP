using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PlanningPoker.Data;
using PlanningPoker.Models;

namespace PlanningPoker.Hubs;

[Authorize]
public class LobbyHub : Hub
{
    private readonly AppDbContext db;

    public LobbyHub(AppDbContext db)
    {
        this.db = db;
    }

    public async Task JoinSessionGroup(string sessionId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId);

        var userIdStr = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userIdStr) && Guid.TryParse(userIdStr, out var userId)
            && Guid.TryParse(sessionId, out var sessionGuid))
        {
            var participant = await db.SessionParticipants
                .FirstOrDefaultAsync(p => p.SessionId == sessionGuid
                    && (p.Id == userId || p.UserId == userId));

            if (participant != null && participant.ConnectionStatus == ConnectionStatus.Disconnected)
            {
                participant.ConnectionStatus = ConnectionStatus.Connected;
                await db.SaveChangesAsync();

                await Clients.Group(sessionId)
                    .SendAsync("ParticipantReconnected", new
                    {
                        participantId = participant.Id,
                        connectionStatus = participant.ConnectionStatus.ToString()
                    });
            }
        }
    }

    public async Task LeaveSessionGroup(string sessionId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, sessionId);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userIdStr = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userIdStr) && Guid.TryParse(userIdStr, out var userId))
        {
            var participant = await db.SessionParticipants
                .FirstOrDefaultAsync(p => p.Id == userId || p.UserId == userId);

            if (participant != null && participant.ConnectionStatus != ConnectionStatus.Left)
            {
                participant.ConnectionStatus = ConnectionStatus.Disconnected;
                await db.SaveChangesAsync();

                await Clients.Group(participant.SessionId.ToString())
                    .SendAsync("ParticipantDisconnected", new
                    {
                        participantId = participant.Id,
                        connectionStatus = participant.ConnectionStatus.ToString()
                    });
            }
        }

        await base.OnDisconnectedAsync(exception);
    }
}