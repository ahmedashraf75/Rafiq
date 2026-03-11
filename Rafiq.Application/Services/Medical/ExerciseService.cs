using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.Medical
{
    public class ExerciseService : IExerciseService
    {
        private readonly IExerciseRepository _exerciseRepo;
        private readonly IFileStorageService _fileStorage;

        public ExerciseService(IExerciseRepository exerciseRepo, IFileStorageService fileStorage)
        {
            _exerciseRepo = exerciseRepo;
            _fileStorage = fileStorage;
        }

        public async Task<ExerciseResponseDto> CreateExerciseAsync(CreateExerciseDto dto)
        {
            string? imageUrl = null;
            if (dto.Image != null)
            {
                imageUrl = await _fileStorage.SaveFileAsync(dto.Image, "exercises");
            }

            var exercise = new Exercise
            {
                Title = dto.Title,
                ShortSummary = dto.ShortSummary,
                FullDescription = dto.FullDescription,
                TargetTrimester = dto.TargetTrimester,
                ImageUrl = imageUrl
            };

            await _exerciseRepo.AddAsync(exercise);
            await _exerciseRepo.SaveChangesAsync();

            return MapToResponse(exercise);
        }

        public async Task<ExerciseResponseDto?> GetExerciseByIdAsync(Guid id)
        {
            var exercise = await _exerciseRepo.GetByIdAsync(id);
            if (exercise == null) return null;
            return MapToResponse(exercise);
        }

        public async Task<List<ExerciseResponseDto>> GetAllExercisesByTrimesterAsync(Trimester trimester)
        {
            var exercises = await _exerciseRepo.GetAllByTrimesterAsync(trimester);
            return exercises.Select(MapToResponse).ToList();
        }

        public async Task DeleteExerciseAsync(Guid id)
        {
            var exercise = await _exerciseRepo.GetByIdAsync(id);
            if (exercise != null)
            {
                await _exerciseRepo.RemoveAsync(exercise);
                await _exerciseRepo.SaveChangesAsync();
            }
        }

        private ExerciseResponseDto MapToResponse(Exercise exercise)
        {
            return new ExerciseResponseDto
            {
                Id = exercise.Id,
                Title = exercise.Title,
                ShortSummary = exercise.ShortSummary,
                FullDescription = exercise.FullDescription,
                ImageUrl = exercise.ImageUrl,
                TargetTrimester = exercise.TargetTrimester
            };
        }
    }
}
