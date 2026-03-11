using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IExerciseRepository
    {
        Task<Exercise?> GetByIdAsync(Guid id);
        Task<List<Exercise>> GetAllByTrimesterAsync(Trimester trimester);
        Task AddAsync(Exercise exercise);
        Task RemoveAsync(Exercise exercise);
        Task SaveChangesAsync();
    }
}
