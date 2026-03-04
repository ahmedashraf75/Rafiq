using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Users;
using Rafiq.Infrastructure.Persistence;

namespace Rafiq.API.Controllers
{
    [ApiController] // <--- ADD THIS: Tells the server this is an API
    [Route("api/[controller]")] // <--- ADD THIS: Sets the URL to /api/cryrecordings
    public class CryRecordingsController : Controller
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

        [HttpPost("analyze")] //✅ Done 
        public async Task<IActionResult> AnalyzeCry(IFormFile file, [FromForm] Guid childId)
        {
            Guid userId = Guid.Parse("c7d3b48a-6a5b-4d63-b201-40545608ef52"); // Temporary 


            // now i will save the file to storage and get the URL 
            var savedPath = await _fileStorage.SaveFileAsync(file, "cries");

            // then i will analyze the audio using the cry analyzer service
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
