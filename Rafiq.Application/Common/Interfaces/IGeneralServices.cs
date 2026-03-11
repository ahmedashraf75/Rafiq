using Rafiq.Application.DTOs.General;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IMemoryService
    {
        Task<MemoryResponseDto> CreateMemoryAsync(CreateMemoryDto dto, Guid motherId);
        Task<MemoryResponseDto?> GetMemoryByIdAsync(Guid id);
        Task<List<MemoryResponseDto>> GetAllMemoriesAsync(Guid motherId);
        Task DeleteMemoryAsync(Guid id, Guid motherId);
    }

    public interface IDocumentService
    {
        Task<DocumentResponseDto> CreateDocumentAsync(CreateDocumentDto dto, Guid motherId);
        Task<DocumentResponseDto?> GetDocumentByIdAsync(Guid id);
        Task<List<DocumentResponseDto>> GetAllDocumentsAsync(Guid motherId);
        Task DeleteDocumentAsync(Guid id, Guid motherId);
    }
}
