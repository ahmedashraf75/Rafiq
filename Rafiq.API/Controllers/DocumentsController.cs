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
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly IMotherProfileRepository _motherProfileRepo;

        public DocumentsController(IDocumentService documentService, IMotherProfileRepository motherProfileRepo)
        {
            _documentService = documentService;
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
        public async Task<IActionResult> CreateDocument([FromForm] CreateDocumentDto dto)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var newDocument = await _documentService.CreateDocumentAsync(dto, motherId);
            return Ok(new { status = "Success", message = "Document created.", data = newDocument });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDocuments()
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var documents = await _documentService.GetAllDocumentsAsync(motherId);
            return Ok(new { status = "Success", data = documents });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDocumentById(Guid id)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            var document = await _documentService.GetDocumentByIdAsync(id);
            if (document == null) return NotFound(new { status = "Error", message = "Document not found." });

            return Ok(new { status = "Success", data = document });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(Guid id)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized();

            await _documentService.DeleteDocumentAsync(id, motherId);
            return Ok(new { status = "Success", message = "Document deleted." });
        }
    }
}
