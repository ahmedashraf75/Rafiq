using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IExerciseService
    {
        Task<ExerciseResponseDto> CreateExerciseAsync(CreateExerciseDto dto);
        Task<ExerciseResponseDto?> GetExerciseByIdAsync(Guid id);
        Task<List<ExerciseResponseDto>> GetAllExercisesByTrimesterAsync(Trimester trimester);
        Task DeleteExerciseAsync(Guid id);
    }
}
