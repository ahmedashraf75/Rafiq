using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Users;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FatherProfileController : ControllerBase
    {
        private readonly IFatherProfileRepository _fatherProfileRepository;

        public FatherProfileController(IFatherProfileRepository fatherProfileRepository)
        {
            _fatherProfileRepository = fatherProfileRepository;
        }

        // -----------------------------------------------------------------------
        // Helper: resolve the currently-logged-in user's ID from the JWT token
        // -----------------------------------------------------------------------
        private Guid GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdString, out Guid parsed) ? parsed : Guid.Empty;
        }

        /// <summary>
        /// PUT api/fatherprofile/device-token
        ///
        /// Called by the father's mobile app on every login/startup to register (or refresh)
        /// the Firebase Cloud Messaging push notification token for his device.
        /// Without this token, push notifications cannot be delivered.
        /// </summary>
        /// <example>
        /// Request body:
        /// { "fcmToken": "eExxx...abc" }
        /// </example>
        [HttpPut("device-token")]
        public async Task<IActionResult> RegisterDeviceToken([FromBody] RegisterFcmTokenDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FcmToken))
                return BadRequest(new { status = "Error", message = "FCM token cannot be empty." });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized();

            var fatherProfile = await _fatherProfileRepository.GetByUserIdAsync(userId);
            if (fatherProfile == null)
                return NotFound(new { status = "Error", message = "Father profile not found." });

            fatherProfile.FcmDeviceToken = dto.FcmToken;
            await _fatherProfileRepository.UpdateAsync(fatherProfile);

            return Ok(new { status = "Success", message = "Device token registered successfully." });
        }
    }
}
