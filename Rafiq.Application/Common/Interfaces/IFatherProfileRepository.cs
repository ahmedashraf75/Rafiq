using Rafiq.Domain.Entities.Users;
using System;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IFatherProfileRepository
    {
        Task<FatherProfile?> GetByUserIdAsync(Guid userId);
        Task UpdateAsync(FatherProfile fatherProfile);
        Task CreateAsync(FatherProfile fatherProfile);
    }
}
