using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Users;
using System;
using System.Linq;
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

        // Allowed image extensions and max size (5 MB)
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public ProfileController(IUserProfileService userProfileService)
        {
            _userProfileService = userProfileService;
        }

        private Guid GetCurrentUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdValue, out var userId) ? userId : Guid.Empty;
        }

        /// <summary>
        /// Get the authenticated user's full profile including profile image URL.
        /// </summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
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

        /// <summary>
        /// Upload or update the current user's profile picture.
        /// Accepted formats: JPG, JPEG, PNG, WEBP. Maximum size: 5 MB.
        /// </summary>
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadProfileImage([FromForm] ProfileImageUploadDto dto)
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { status = "Error", message = "Invalid or missing authentication token." });
            }

            var image = dto?.Image;
            if (image == null || image.Length == 0)
            {
                return BadRequest(new { status = "Error", message = "No image file provided." });
            }

            if (image.Length > MaxFileSizeBytes)
            {
                return BadRequest(new { status = "Error", message = "Image file size exceeds the 5 MB limit." });
            }

            var ext = System.IO.Path.GetExtension(image.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                return BadRequest(new
                {
                    status = "Error",
                    message = $"Invalid file type '{ext}'. Allowed types: {string.Join(", ", AllowedExtensions)}."
                });
            }

            try
            {
                var imageUrl = await _userProfileService.UploadProfilePictureAsync(userId, image);
                return Ok(new
                {
                    status = "Success",
                    message = "Profile picture uploaded successfully.",
                    data = new { profileImageUrl = imageUrl }
                });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { status = "Error", message = ex.Message });
            }
        }

        /// <summary>
        /// Delete the current user's profile picture.
        /// </summary>
        [HttpDelete("image")]
        public async Task<IActionResult> DeleteProfileImage()
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { status = "Error", message = "Invalid or missing authentication token." });
            }

            var deleted = await _userProfileService.DeleteProfilePictureAsync(userId);
            if (!deleted)
            {
                return NotFound(new { status = "Error", message = "User not found." });
            }

            return Ok(new { status = "Success", message = "Profile picture deleted successfully." });
        }

        /// <summary>
        /// Get only the profile picture URL of the current user.
        /// </summary>
        [HttpGet("image")]
        public async Task<IActionResult> GetProfileImage()
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { status = "Error", message = "Invalid or missing authentication token." });
            }

            var imageUrl = await _userProfileService.GetProfilePictureAsync(userId);
            return Ok(new
            {
                status = "Success",
                data = new { profileImageUrl = imageUrl }
            });
        }
    }
}
