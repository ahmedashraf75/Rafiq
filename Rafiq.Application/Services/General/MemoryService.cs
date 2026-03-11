using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.General;
using Rafiq.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.General
{
    public class MemoryService : IMemoryService
    {
        private readonly IMemoryRepository _memoryRepo;
        private readonly IFileStorageService _fileStorage;

        public MemoryService(IMemoryRepository memoryRepo, IFileStorageService fileStorage)
        {
            _memoryRepo = memoryRepo;
            _fileStorage = fileStorage;
        }

        public async Task<MemoryResponseDto> CreateMemoryAsync(CreateMemoryDto dto, Guid motherId)
        {
            string? imageUrl = null;
            if (dto.Image != null)
            {
                imageUrl = await _fileStorage.SaveFileAsync(dto.Image, "memories");
            }

            var memory = new Memory
            {
                MotherProfileId = motherId,
                Title = dto.Title ?? "Untitled Memory",
                Description = dto.Description ?? "",
                Date = dto.Date ?? DateTime.UtcNow,
                ImageUrl = imageUrl
            };

            await _memoryRepo.AddAsync(memory);
            await _memoryRepo.SaveChangesAsync();

            var savedMemory = await _memoryRepo.GetByIdAsync(memory.Id);
            return MapToResponse(savedMemory!);
        }

        public async Task<MemoryResponseDto?> GetMemoryByIdAsync(Guid id)
        {
            var memory = await _memoryRepo.GetByIdAsync(id);
            if (memory == null) return null;
            return MapToResponse(memory);
        }

        public async Task<List<MemoryResponseDto>> GetAllMemoriesAsync(Guid motherId)
        {
            var memories = await _memoryRepo.GetAllByMotherIdAsync(motherId);
            return memories.Select(MapToResponse).ToList();
        }

        public async Task DeleteMemoryAsync(Guid id, Guid motherId)
        {
            var memory = await _memoryRepo.GetByIdAsync(id);
            if (memory != null && memory.MotherProfileId == motherId)
            {
                await _memoryRepo.RemoveAsync(memory);
                await _memoryRepo.SaveChangesAsync();
            }
        }

        private MemoryResponseDto MapToResponse(Memory memory)
        {
            var timeSpan = DateTime.UtcNow - memory.Date;
            var timeAgo = timeSpan.TotalDays < 1 
                ? "Today" 
                : $"{(int)timeSpan.TotalDays} days ago";

            return new MemoryResponseDto
            {
                Id = memory.Id,
                Title = memory.Title,
                Description = memory.Description,
                ImageUrl = memory.ImageUrl,
                Date = memory.Date,
                TimeAgo = timeAgo
            };
        }
    }
}
