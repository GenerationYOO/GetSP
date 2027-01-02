using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlanningPoker.Contracts.YouTrack;
using PlanningPoker.Exceptions.YouTrack;
using PlanningPoker.Services.YouTrack.YouTrackConnectionService;
using PlanningPoker.Services.YouTrack.YouTrackImportService;
using PlanningPoker.Services.YouTrack.YouTrackIssueService;
using PlanningPoker.Services.YouTrack.YouTrackProjectService;
using System.Security.Claims;

namespace PlanningPoker.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/v1/integrations/youtrack")]
    public class YouTrackController : ControllerBase
    {
        private const string AnonymousOwnerCookieName = "youtrack-connection-owner";

        private readonly IYouTrackConnectionService youTrackConnectionService;
        private readonly IYouTrackProjectService youTrackProjectService;
        private readonly IYouTrackIssueService youTrackIssueService;
        private readonly IYouTrackImportService youTrackImportService;

        public YouTrackController(
            IYouTrackConnectionService youTrackConnectionService,
            IYouTrackProjectService youTrackProjectService,
            IYouTrackIssueService youTrackIssueService,
            IYouTrackImportService youTrackImportService    )
        {
            this.youTrackConnectionService = youTrackConnectionService;
            this.youTrackProjectService = youTrackProjectService;
            this.youTrackIssueService = youTrackIssueService;
            this.youTrackImportService = youTrackImportService;
        }

        [HttpPost("connect")]
        public async Task<IActionResult> ConnectYouTrack([FromBody] ConnectYouTrackRequest request)
        {
            if (!TryGetConnectionOwner(out var owner))
                return Unauthorized();

            try
            {
                var result = await youTrackConnectionService.ConnectYouTrack(request, owner);
                return Ok(result);
            }
            catch (YouTrackConnectionException ex)
            {
                return MapConnectionException(ex);
            }
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetConnectedYouTrackUser()
        {
            if (!TryGetConnectionOwner(out var owner))
                return Unauthorized();

            try
            {
                var user = await youTrackConnectionService.GetCurrentUserAsync(owner);
                return user == null
                    ? NotFound(new { message = "Подключение YouTrack не найдено или истекло." })
                    : Ok(user);
            }
            catch (YouTrackConnectionException ex)
            {
                return MapConnectionException(ex);
            }
        }

        [HttpGet("projects")]
        public async Task<IActionResult> GetYouTrackProjects()
        {
            if (!TryGetConnectionOwner(out var owner))
                return Unauthorized();

            try
            {
                var projects = await youTrackProjectService.GetYouTrackProjectIdAsync(owner);
                return Ok(projects);
            }
            catch (YouTrackConnectionException ex)
            {
                return MapConnectionException(ex);
            }
        }

        [HttpGet("projects/{projectId}/issues")]
        public async Task<IActionResult> GetYouTrackIssues(string projectId)
        {
            if (!TryGetConnectionOwner(out var owner))
                return Unauthorized();

            try
            {
                await youTrackProjectService.SetSelectedProjectIdAsync(owner, projectId);
                var issues = await youTrackIssueService.GetYouTrackIssuesAsync(owner, projectId);
                return Ok(issues);
            }
            catch (YouTrackConnectionException ex)
            {
                return MapConnectionException(ex);
            }
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportYouTrackIssues([FromBody] YouTrackImportRequest request)
        {
            if (!TryGetConnectionOwner(out var owner))
                return Unauthorized();
            try
            {
                var importResult = await youTrackImportService.ImportYouTrackIssuesAsync(owner, request.IssueIds);
                return Ok(importResult);
            }
            catch (YouTrackConnectionException ex)
            {
                return MapConnectionException(ex);
            }
        }

        private bool TryGetConnectionOwner(out YouTrackConnectionOwner owner)
        {
            var subject = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.Identity?.IsAuthenticated == true)
            {
                if (!Guid.TryParse(subject, out var authenticatedOwnerId))
                {
                    owner = null!;
                    return false;
                }

                owner = new YouTrackConnectionOwner
                {
                    OwnerId = authenticatedOwnerId,
                    OwnerType = User.IsInRole("Guest")
                        ? YouTrackConnectionOwnerType.Guest
                        : YouTrackConnectionOwnerType.User
                };
                return true;
            }

            if (!Request.Cookies.TryGetValue(AnonymousOwnerCookieName, out var anonymousOwnerId)
                || !Guid.TryParse(anonymousOwnerId, out var guestOwnerId))
            {
                guestOwnerId = Guid.NewGuid();
                Response.Cookies.Append(AnonymousOwnerCookieName, guestOwnerId.ToString(), new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    IsEssential = true,
                    Expires = DateTimeOffset.UtcNow.AddYears(1)
                });
            }

            owner = new YouTrackConnectionOwner
            {
                OwnerId = guestOwnerId,
                OwnerType = YouTrackConnectionOwnerType.Guest
            };
            return true;
        }

        private IActionResult MapConnectionException(YouTrackConnectionException ex) => ex.Error switch
        {
            YouTrackConnectionError.InvalidToken => Unauthorized(new
            {
                error = "INVALID_TOKEN",
                message = ex.Message
            }),
            YouTrackConnectionError.AccessDenied => StatusCode(403, new
            {
                error = "ACCESS_DENIED",
                message = ex.Message
            }),
            YouTrackConnectionError.InvalidUrl => BadRequest(new
            {
                error = "INVALID_URL",
                message = ex.Message
            }),
            YouTrackConnectionError.YouTrackUnavailable => StatusCode(503, new
            {
                error = "YOUTRACK_UNAVAILABLE",
                message = ex.Message
            }),
            YouTrackConnectionError.Timeout => StatusCode(504, new
            {
                error = "TIMEOUT",
                message = ex.Message
            }),
            YouTrackConnectionError.ConnectionNotFound => NotFound(new
            {
                error = "CONNECTION_NOT_FOUND",
                message = ex.Message
            }),
            YouTrackConnectionError.NoImportedTasks => BadRequest(new
            {
                error = "NO_IMPORTED_TASKS",
                message = ex.Message
            }),
            _ => StatusCode(500, new
            {
                error = "INTERNAL_SERVER_ERROR",
                message = "Произошла непредвиденная ошибка."
            })
        };
    }
}
