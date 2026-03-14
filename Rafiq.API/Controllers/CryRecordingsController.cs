using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CryRecordingsController : ControllerBase
    {
        private readonly IFileStorageService _fileStorage;
        private readonly ICryAnalysisService _cryAnalyzer;
        private readonly ApplicationDbContext _context;

        public CryRecordingsController(
            IFileStorageService fileStorage,
            ICryAnalysisService cryAnalyzer,
            ApplicationDbContext context)
        {
            _fileStorage = fileStorage;
            _cryAnalyzer = cryAnalyzer;
            _context = context;
        }

        /// <summary>
        /// Resolves the ApplicationUser.Id for the currently logged-in user from the JWT token.
        /// Returns Guid.Empty if the token is missing or invalid.
        /// </summary>
        private Guid GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdString, out Guid parsed) ? parsed : Guid.Empty;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeCry(IFormFile file, [FromForm] Guid childId)
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized(new { status = "Error", message = "Invalid or missing authentication token." });

            // Save the audio file and get the stored path
            var savedPath = await _fileStorage.SaveFileAsync(file, "cries");

            // Analyze the audio using the AI cry analysis service
            var result = await _cryAnalyzer.AnalyzeAudioAsync(savedPath);

            var recording = new CryRecording
            {
                AudioUrl = savedPath,
                AnalysisResult = $"{result.Reason} ({result.Confidence * 100:0}%)",
                UploadedAt = DateTime.UtcNow,
                UploadedById = userId,
                ChildID = childId,
                Note = "Analyzed by AI"
            };

            _context.CryRecordings.Add(recording);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                status = "Success",
                reason = result.Reason.ToString(),
                confidence = result.Confidence,
                audioUrl = savedPath,
                recordingId = recording.Id
            });
        }
    }
}
