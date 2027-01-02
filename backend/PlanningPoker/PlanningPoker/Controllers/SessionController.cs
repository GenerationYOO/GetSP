using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlanningPoker.Contracts.Sessions;
using PlanningPoker.Services.Session;
using System.Security.Claims;

namespace PlanningPoker.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize] 
public class SessionsController : ControllerBase
{
    private readonly ISessionService sessionService;

    public SessionsController(ISessionService sessionService)
    {
        this.sessionService = sessionService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSessionRequest request)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.CreateSessionAsync(request, userId);

        return StatusCode(201, result);
    }

    [HttpGet("join/{code}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCode(string code)
    {
        var session = await sessionService.GetSessionByCodeAsync(code);
        return Ok(session);
    }

    [HttpPost("join/{code}")]
    [AllowAnonymous]
    public async Task<IActionResult> JoinAsGuest(string code, [FromBody] JoinSessionRequest request)
    {
        Guid? userId = null;
        Guid? participantId = null;

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = User.FindFirstValue(ClaimTypes.Role);

        if (!string.IsNullOrEmpty(userIdStr) && Guid.TryParse(userIdStr, out var parsed))
        {
            if (role == "Guest")
                participantId = parsed; 
            else
                userId = parsed;        
        }

        var result = await sessionService.JoinAsGuestAsync(code, request, userId, participantId);
        return Ok(result);
    }

    [HttpPost("guest")]
    [AllowAnonymous] 
    public async Task<IActionResult> CreateGuestSession([FromBody] CreateGuestSessionRequest request)
    {
        var result = await sessionService.CreateGuestSessionAsync(request);
        return StatusCode(201, result);
    }

    [HttpPost("join/{code}/user")]
    [Authorize]
    public async Task<IActionResult> JoinAsUser(string code)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "Guest")
            return Forbid(); 

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.JoinAsUserAsync(code, userId);
        return Ok(result);
    }

    [HttpGet("{id}/lobby")]
    [Authorize]
    public async Task<IActionResult> GetLobby(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.GetLobbyAsync(id, userId);
        return Ok(result);
    }

    [HttpPost("{id}/start")]
    [Authorize]
    public async Task<IActionResult> StartSession(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        await sessionService.StartSessionAsync(id, userId);

        return Ok(new { message = "Оценка началась", sessionId = id });
    }

    [HttpGet("{id}/tasks")]
    [Authorize]
    public async Task<IActionResult> GetTasks(Guid id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.GetSessionTasksAsync(id, userId);
        return Ok(result);
    }

    [HttpDelete("{sessionId}/participants/{participantId}")]
    [Authorize]
    public async Task<IActionResult> RemoveParticipant(Guid sessionId, Guid participantId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        await sessionService.RemoveParticipantAsync(sessionId, participantId, userId);
        return NoContent();
    }

    [HttpPost("{sessionId}/leave")]
    [Authorize]
    public async Task<IActionResult> LeaveSession(Guid sessionId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        await sessionService.LeaveSessionAsync(sessionId, userId);
        return NoContent();
    }

    [HttpGet("{sessionId}/voting")]
    [Authorize]
    public async Task<IActionResult> GetVotingState(Guid sessionId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.GetVotingStateAsync(sessionId, userId);
        return Ok(result);
    }

    [HttpPost("{sessionId}/next-task")]
    [Authorize]
    public async Task<IActionResult> NextTask(Guid sessionId, [FromBody] NextTaskRequest? request)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        await sessionService.NextTaskAsync(sessionId, userId, request?.FinalStoryPoints);
        return Ok(new { message = "Переход выполнен" });
    }

    [HttpGet("{sessionId}/upcoming-tasks")]
    [Authorize]
    public async Task<IActionResult> GetUpcomingTasks(Guid sessionId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await sessionService.GetUpcomingTasksAsync(sessionId, userId);
        return Ok(result);
    }
}