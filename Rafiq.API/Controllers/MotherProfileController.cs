using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Added Authorize based on context
    public class MotherProfileController : ControllerBase
    {
        private readonly IMotherProfileService _motherProfileService;
        private readonly IMotherProfileRepository _motherProfileRepo;

        public MotherProfileController(IMotherProfileService motherProfileService, IMotherProfileRepository motherProfileRepo)
        {
            _motherProfileService = motherProfileService;
            _motherProfileRepo = motherProfileRepo;
        }

        private async Task<Guid> GetMotherIdAsync()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdString, out Guid parsedId))
            {
                var profile = await _motherProfileRepo.GetByUserIdAsync(parsedId);
                if (profile != null) return profile.Id;
            }
            return Guid.Empty; 
        }

        [HttpGet("children")]
        public async Task<IActionResult> GetMyChildren()
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var children = await _motherProfileService.GetMyChildrenAsync(motherId);
            return Ok(new { status = "Success", data = children });
        }

        [HttpPost("baby")]
        public async Task<IActionResult> CreateBabyProfile([FromBody] CreateBabyProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            try
            {
                var newBaby = await _motherProfileService.CreateBabyProfileAsync(motherId, dto);
                return Ok(new { status = "Success", message = "Baby profile created successfully.", data = newBaby });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { status = "Error", message = ex.Message });
            }
        }

        [HttpPost("link-father")]
        public async Task<IActionResult> LinkFather([FromBody] LinkFatherDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var isLinked = await _motherProfileService.LinkFatherByEmailAsync(motherId, dto.FatherEmail);
            
            if (!isLinked)
            {
                return NotFound(new { status = "Error", message = "Could not find a Father account registered with this email, or they do not have a full profile." });
            }

            return Ok(new { status = "Success", message = "Father profile successfully linked via email." });
        }

        [HttpPut("edit")]
        public async Task<IActionResult> EditProfile([FromBody] EditMotherProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var result = await _motherProfileService.EditProfileAsync(motherId, dto);
            if (!result)
            {
                return BadRequest(new { status = "Error", message = "Failed to update profile." });
            }

            return Ok(new { status = "Success", message = "Profile updated successfully." });
        }

        [HttpDelete("delete-account")]
        public async Task<IActionResult> DeleteAccount()
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var result = await _motherProfileService.DeleteAccountAsync(motherId);
            if (!result)
            {
                return BadRequest(new { status = "Error", message = "Failed to delete account." });
            }

            return Ok(new { status = "Success", message = "Account deleted successfully." });
        }
    }
}
