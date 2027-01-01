using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlanningPoker.Contracts.Voting;
using PlanningPoker.Services.Session;
using System.Security.Claims;

namespace PlanningPoker.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize]
public class RoundsController : ControllerBase
{
    private readonly ISessionService sessionService;

    public RoundsController(ISessionService sessionService)
    {
        this.sessionService = sessionService;
    }

    [HttpPost("{roundId}/votes")]
    public async Task<IActionResult> SubmitVote(Guid roundId, [FromBody] SubmitVoteRequest request)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.SubmitVoteAsync(roundId, userId, request);
        return Ok(result);
    }

    [HttpPost("{roundId}/reveal")]
    public async Task<IActionResult> Reveal(Guid roundId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        await sessionService.RevealRoundAsync(roundId, userId);
        return Ok(new { message = "Карточки раскрыты" });
    }
}