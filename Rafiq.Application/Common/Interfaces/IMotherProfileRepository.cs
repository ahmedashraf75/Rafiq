using Rafiq.Domain.Entities.Users;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IMotherProfileRepository
    {
        Task CreateAsync(MotherProfile motherProfile);
        Task<MotherProfile?> GetByUserIdAsync(Guid userId);
    }
}
