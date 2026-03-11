using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.General;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Enforce JWT Authentication
    public class MemoriesController : ControllerBase
    {
        private readonly IMemoryService _memoryService;
        private readonly IMotherProfileRepository _motherProfileRepo;

        public MemoriesController(IMemoryService memoryService, IMotherProfileRepository motherProfileRepo)
        {
            _memoryService = memoryService;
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
            return Guid.Empty; // Token must be provided due to [Authorize]
        }

        [HttpPost]
        public async Task<IActionResult> CreateMemory([FromForm] CreateMemoryDto dto)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var newMemory = await _memoryService.CreateMemoryAsync(dto, motherId);
            return Ok(new { status = "Success", message = "Memory created.", data = newMemory });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMemories()
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var memories = await _memoryService.GetAllMemoriesAsync(motherId);
            return Ok(new { status = "Success", data = memories });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMemoryById(Guid id)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var memory = await _memoryService.GetMemoryByIdAsync(id);
            if (memory == null) return NotFound(new { status = "Error", message = "Memory not found." });

            return Ok(new { status = "Success", data = memory });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMemory(Guid id)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            await _memoryService.DeleteMemoryAsync(id, motherId);
            return Ok(new { status = "Success", message = "Memory deleted." });
        }
    }
}
