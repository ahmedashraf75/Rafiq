using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.General;
using Rafiq.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.General
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepo;
        private readonly IFileStorageService _fileStorage;

        public DocumentService(IDocumentRepository documentRepo, IFileStorageService fileStorage)
        {
            _documentRepo = documentRepo;
            _fileStorage = fileStorage;
        }

        public async Task<DocumentResponseDto> CreateDocumentAsync(CreateDocumentDto dto, Guid motherId)
        {
            string? fileUrl = null;
            if (dto.File != null)
            {
                fileUrl = await _fileStorage.SaveFileAsync(dto.File, "documents");
            }

            var document = new Document
            {
                MotherProfileId = motherId,
                Title = dto.Title ?? "Untitled Document",
                Description = dto.Description ?? "",
                Date = dto.Date ?? DateTime.UtcNow,
                FileUrl = fileUrl
            };

            await _documentRepo.AddAsync(document);
            await _documentRepo.SaveChangesAsync();

            var savedDocument = await _documentRepo.GetByIdAsync(document.Id);
            return MapToResponse(savedDocument!);
        }

        public async Task<DocumentResponseDto?> GetDocumentByIdAsync(Guid id)
        {
            var document = await _documentRepo.GetByIdAsync(id);
            if (document == null) return null;
            return MapToResponse(document);
        }

        public async Task<List<DocumentResponseDto>> GetAllDocumentsAsync(Guid motherId)
        {
            var documents = await _documentRepo.GetAllByMotherIdAsync(motherId);
            return documents.Select(MapToResponse).ToList();
        }

        public async Task DeleteDocumentAsync(Guid id, Guid motherId)
        {
            var document = await _documentRepo.GetByIdAsync(id);
            if (document != null && document.MotherProfileId == motherId)
            {
                await _documentRepo.RemoveAsync(document);
                await _documentRepo.SaveChangesAsync();
            }
        }

        private DocumentResponseDto MapToResponse(Document document)
        {
            var timeSpan = DateTime.UtcNow - document.Date;
            var timeAgo = timeSpan.TotalDays < 1 
                ? "Today" 
                : $"{(int)timeSpan.TotalDays} days ago";

            return new DocumentResponseDto
            {
                Id = document.Id,
                Title = document.Title,
                Description = document.Description,
                FileUrl = document.FileUrl,
                Date = document.Date,
                TimeAgo = timeAgo
            };
        }
    }
}
