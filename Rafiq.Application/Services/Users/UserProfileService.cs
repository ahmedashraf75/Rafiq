using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Users;
using Rafiq.Domain.Entities.Users;
using System;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.Users
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUserAccountRepository _userAccountRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileStorageService _fileStorage;

        public UserProfileService(
            IUserAccountRepository userAccountRepository,
            UserManager<ApplicationUser> userManager,
            IFileStorageService fileStorage)
        {
            _userAccountRepository = userAccountRepository;
            _userManager = userManager;
            _fileStorage = fileStorage;
        }

        public async Task<AuthenticatedUserProfileDto?> GetAuthenticatedUserProfileAsync(Guid userId)
        {
            var profile = await _userAccountRepository.GetAuthenticatedUserProfileAsync(userId);
            if (profile == null)
            {
                return null;
            }

            profile.User.Name = string.IsNullOrWhiteSpace(profile.User.Name)
                ? profile.User.Email
                : profile.User.Name;

            // Enrich with profile image from ApplicationUser
            var appUser = await _userManager.FindByIdAsync(userId.ToString());
            if (appUser != null)
            {
                profile.User.ProfileImageUrl = appUser.ProfileImageUrl;
            }

            EnrichPregnancyDetails(profile.MotherProfile);
            EnrichPregnancyDetails(profile.FatherProfile?.LinkedMotherProfile);

            return profile;
        }

        public async Task<string> UploadProfilePictureAsync(Guid userId, IFormFile image)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            var imageUrl = await _fileStorage.SaveFileAsync(image, "profile-pictures");

            user.ProfileImageUrl = imageUrl;
            user.UpdatedAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return imageUrl;
        }

        public async Task<bool> DeleteProfilePictureAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return false;

            user.ProfileImageUrl = null;
            user.UpdatedAt = DateTime.UtcNow;
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<string?> GetProfilePictureAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            return user?.ProfileImageUrl;
        }

        private static void EnrichPregnancyDetails(AuthenticatedMotherProfileDto? motherProfile)
        {
            if (motherProfile == null)
            {
                return;
            }

            EnrichPregnancyDetailsInternal(
                motherProfile.IsPregnant,
                motherProfile.PregnancyDueDate,
                week => motherProfile.CurrentPregnancyWeek = week,
                month => motherProfile.CurrentPregnancyMonth = month);
        }

        private static void EnrichPregnancyDetails(AuthenticatedLinkedMotherProfileDto? motherProfile)
        {
            if (motherProfile == null)
            {
                return;
            }

            EnrichPregnancyDetailsInternal(
                motherProfile.IsPregnant,
                motherProfile.PregnancyDueDate,
                week => motherProfile.CurrentPregnancyWeek = week,
                month => motherProfile.CurrentPregnancyMonth = month);
        }

        private static void EnrichPregnancyDetailsInternal(
            bool isPregnant,
            DateTime? pregnancyDueDate,
            Action<int?> setWeek,
            Action<int?> setMonth)
        {
            if (!isPregnant || !pregnancyDueDate.HasValue)
            {
                setWeek(null);
                setMonth(null);
                return;
            }

            var remainingWeeks = (int)Math.Ceiling((pregnancyDueDate.Value - DateTime.UtcNow).TotalDays / 7d);
            var currentWeek = Math.Clamp(40 - remainingWeeks, 1, 40);

            setWeek(currentWeek);
            setMonth((int)Math.Ceiling(currentWeek / 4d));
        }
    }
}
