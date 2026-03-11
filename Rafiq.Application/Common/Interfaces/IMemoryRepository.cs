using Rafiq.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IMemoryRepository
    {
        Task<Memory?> GetByIdAsync(Guid id);
        Task<List<Memory>> GetAllByMotherIdAsync(Guid motherId);
        Task AddAsync(Memory memory);
        Task RemoveAsync(Memory memory);
        Task SaveChangesAsync();
    }
}
