using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IGrowthRecordRepository
    {
        Task AddAsync(GrowthRecord growthRecord);
        Task<List<GrowthRecord>> GetByChildIdAsync(Guid childId);
        Task SaveChangesAsync();
    }
}
