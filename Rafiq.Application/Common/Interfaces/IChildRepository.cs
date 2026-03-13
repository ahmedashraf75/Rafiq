using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IChildRepository
    {
        Task AddAsync(Child child);
        Task<Child?> GetByIdAsync(Guid childId);
        Task<List<Child>> GetByMotherIdAsync(Guid motherProfileId);
    }
}
