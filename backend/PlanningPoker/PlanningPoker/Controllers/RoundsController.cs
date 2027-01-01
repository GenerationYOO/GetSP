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

    [HttpPost("/api/v1/tasks/{taskId}/rounds")]
    [Authorize]
    public async Task<IActionResult> CreateNewRound(Guid taskId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.CreateNewRoundAsync(taskId, userId);
        return StatusCode(201, result);
    }

    [HttpGet("{roundId}/statistics")]
    [Authorize]
    public async Task<IActionResult> GetStatistics(Guid roundId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.GetStatisticsAsync(roundId, userId);
        return Ok(result);
    }

    [HttpGet("{roundId}/votes")]
    [Authorize]
    public async Task<IActionResult> GetVotes(Guid roundId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.GetVotesAsync(roundId, userId);
        return Ok(result);
    }
}