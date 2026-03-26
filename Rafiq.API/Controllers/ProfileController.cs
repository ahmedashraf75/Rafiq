using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;

        public ProfileController(IUserProfileService userProfileService)
        {
            _userProfileService = userProfileService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdValue, out var userId))
            {
                return Unauthorized(new { status = "Error", message = "Invalid or missing authentication token." });
            }

            var profile = await _userProfileService.GetAuthenticatedUserProfileAsync(userId);
            if (profile == null)
            {
                return NotFound(new { status = "Error", message = "Authenticated user profile was not found." });
            }

            return Ok(new
            {
                status = "Success",
                data = profile
            });
        }
    }
}
