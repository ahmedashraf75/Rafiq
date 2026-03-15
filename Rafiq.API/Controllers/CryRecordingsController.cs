using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CryRecordingsController : ControllerBase
    {
        private static readonly string[] AllowedAudioContentTypes =
        {
            "audio/wav",
            "audio/x-wav",
            "audio/mpeg",
            "audio/mp3",
            "audio/mp4",
            "audio/webm",
            "audio/ogg",
            "application/octet-stream"
        };

        private const long MaxAudioFileSizeBytes = 15 * 1024 * 1024;

        private readonly ICryAnalysisService _cryAnalyzer;
        private readonly ApplicationDbContext _context;

        public CryRecordingsController(
            ICryAnalysisService cryAnalyzer,
            ApplicationDbContext context)
        {
            _cryAnalyzer = cryAnalyzer;
            _context = context;
        }

        private Guid GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdString, out Guid parsed) ? parsed : Guid.Empty;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeCry([FromForm] IFormFile file, [FromForm] Guid childId)
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(new { status = "Error", message = "Invalid or missing authentication token." });
            }

            if (childId == Guid.Empty)
            {
                return BadRequest(new { status = "Error", message = "ChildId is required." });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { status = "Error", message = "Audio file is required." });
            }

            if (file.Length > MaxAudioFileSizeBytes)
            {
                return BadRequest(new
                {
                    status = "Error",
                    message = $"Audio file size must be less than {MaxAudioFileSizeBytes / (1024 * 1024)} MB."
                });
            }

            if (!AllowedAudioContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new { status = "Error", message = "Unsupported audio content type." });
            }

            var childExists = await _context.Children
                .AnyAsync(c => c.Id == childId, HttpContext.RequestAborted);

            if (!childExists)
            {
                return NotFound(new { status = "Error", message = "Child not found." });
            }

            await using var audioStream = file.OpenReadStream();

            var result = await _cryAnalyzer.AnalyzeAudioAsync(
                audioStream,
                file.FileName,
                file.ContentType,
                HttpContext.RequestAborted);

            var recording = new CryRecording
            {
                AudioUrl = null,
                OriginalFileName = file.FileName,
                ContentType = file.ContentType,
                FileSizeBytes = file.Length,
                AnalysisResult = $"{result}",
                UploadedAt = DateTime.UtcNow,
                UploadedById = userId,
                ChildID = childId,
                Note = "Analyzed by AI"
            };

            await _context.CryRecordings.AddAsync(recording, HttpContext.RequestAborted);
            await _context.SaveChangesAsync(HttpContext.RequestAborted);

            return Ok(new
            {
                status = "Success",
                reason = result,
                metadata = new
                {
                    fileName = recording.OriginalFileName,
                    contentType = recording.ContentType,
                    fileSizeBytes = recording.FileSizeBytes
                },
                recordingId = recording.Id
            });
        }
    }
}
