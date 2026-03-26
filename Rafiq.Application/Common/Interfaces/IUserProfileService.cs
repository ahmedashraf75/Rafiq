using Rafiq.Application.DTOs.Users;
using System;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IUserProfileService
    {
        Task<AuthenticatedUserProfileDto?> GetAuthenticatedUserProfileAsync(Guid userId);
    }
}
