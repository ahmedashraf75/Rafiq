using Microsoft.AspNetCore.Http;
using Rafiq.Application.DTOs.Users;
using System;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IUserProfileService
    {
        Task<AuthenticatedUserProfileDto?> GetAuthenticatedUserProfileAsync(Guid userId);
        Task<string> UploadProfilePictureAsync(Guid userId, IFormFile image);
        Task<bool> DeleteProfilePictureAsync(Guid userId);
        Task<string?> GetProfilePictureAsync(Guid userId);
    }
}
