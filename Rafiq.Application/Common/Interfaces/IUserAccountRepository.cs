using Rafiq.Application.DTOs.Users;
using Rafiq.Domain.Entities.Users;
using System;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IUserAccountRepository
    {
        Task<ApplicationUser?> FindByIdentifierAsync(string identifier);
        Task<AuthenticatedUserProfileDto?> GetAuthenticatedUserProfileAsync(Guid userId);
    }
}
