using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Users;
using System;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.Users
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUserAccountRepository _userAccountRepository;

        public UserProfileService(IUserAccountRepository userAccountRepository)
        {
            _userAccountRepository = userAccountRepository;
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

            EnrichPregnancyDetails(profile.MotherProfile);
            EnrichPregnancyDetails(profile.FatherProfile?.LinkedMotherProfile);

            return profile;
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
