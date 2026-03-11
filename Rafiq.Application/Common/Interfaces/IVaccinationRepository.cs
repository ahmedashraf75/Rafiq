using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IVaccinationRepository
    {
        Task<Vaccination?> GetByIdAsync(Guid id);
        Task<List<Vaccination>> GetAllByChildIdAsync(Guid childId);
        Task AddAsync(Vaccination vaccination);
        Task UpdateAsync(Vaccination vaccination);
        Task RemoveAsync(Vaccination vaccination);
        Task SaveChangesAsync();
    }
}
