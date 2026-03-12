using Rafiq.Domain.Entities.Users;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task UpdateAsync(RefreshToken refreshToken);
        Task<System.Collections.Generic.IEnumerable<RefreshToken>> GetAllTokensByUserIdAsync(System.Guid userId);
    }
}
