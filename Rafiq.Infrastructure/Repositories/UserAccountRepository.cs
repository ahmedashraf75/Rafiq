using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Users;
using Rafiq.Domain.Entities.Users;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Repositories
{
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public UserAccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApplicationUser?> FindByIdentifierAsync(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier))
            {
                return null;
            }

            var trimmedIdentifier = identifier.Trim();
            var normalizedEmail = trimmedIdentifier.ToUpperInvariant();

            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user =>
                    !user.IsDeleted &&
                    (
                        user.NormalizedEmail == normalizedEmail ||
                        user.Email == trimmedIdentifier ||
                        user.PhoneNumber == trimmedIdentifier
                    ));
        }

        public async Task<AuthenticatedUserProfileDto?> GetAuthenticatedUserProfileAsync(Guid userId)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(user => user.Id == userId && !user.IsDeleted)
                .Select(user => new AuthenticatedUserProfileDto
                {
                    User = new AuthenticatedUserBasicInfoDto
                    {
                        Id = user.Id,
                        Name = ((user.FirstName ?? string.Empty) + " " + (user.LastName ?? string.Empty)).Trim(),
                        Email = user.Email ?? string.Empty,
                        Role = (
                            from userRole in _context.UserRoles
                            join role in _context.Roles on userRole.RoleId equals role.Id
                            where userRole.UserId == user.Id
                            orderby role.Name == RoleNames.Admin
                            select role.Name
                        ).FirstOrDefault() ?? string.Empty,
                        DateOfBirth = user.DateOfBirth,
                        IsEmailVerified = user.IsEmailVerified
                    },
                    MotherProfile = user.MotherProfile == null
                        ? null
                        : new AuthenticatedMotherProfileDto
                        {
                            Id = user.MotherProfile.Id,
                            IsPregnant = user.MotherProfile.IsPregnant,
                            PregnancyDueDate = user.MotherProfile.PregnancyDueDate,
                            Bio = user.MotherProfile.Bio,
                            Children = user.MotherProfile.Children
                                .Where(child => !child.IsDeleted)
                                .OrderBy(child => child.DateOfBirth)
                                .Select(child => new AuthenticatedChildProfileDto
                                {
                                    Id = child.Id,
                                    FirstName = child.FirstName,
                                    LastName = child.LastName,
                                    Nickname = child.Nickname,
                                    Gender = child.Gender,
                                    DateOfBirth = child.DateOfBirth,
                                    Height = child.Height,
                                    Weight = child.Weight,
                                    BloodType = child.BloodType
                                })
                                .ToList()
                        },
                    FatherProfile = user.FatherProfile == null
                        ? null
                        : new AuthenticatedFatherProfileDto
                        {
                            Id = user.FatherProfile.Id,
                            PartnerEmail = user.FatherProfile.PartnerEmail,
                            IsConnectionApproved = user.FatherProfile.IsConnectionApproved,
                            LinkedMotherProfile =
                                user.FatherProfile.IsConnectionApproved && user.FatherProfile.LinkedMotherProfile != null
                                    ? new AuthenticatedLinkedMotherProfileDto
                                    {
                                        Id = user.FatherProfile.LinkedMotherProfile.Id,
                                        Name = (
                                            (user.FatherProfile.LinkedMotherProfile.User.FirstName ?? string.Empty) +
                                            " " +
                                            (user.FatherProfile.LinkedMotherProfile.User.LastName ?? string.Empty)
                                        ).Trim(),
                                        Email = user.FatherProfile.LinkedMotherProfile.User.Email ?? string.Empty,
                                        IsPregnant = user.FatherProfile.LinkedMotherProfile.IsPregnant,
                                        PregnancyDueDate = user.FatherProfile.LinkedMotherProfile.PregnancyDueDate,
                                        Children = user.FatherProfile.LinkedMotherProfile.Children
                                            .Where(child => !child.IsDeleted)
                                            .OrderBy(child => child.DateOfBirth)
                                            .Select(child => new AuthenticatedChildProfileDto
                                            {
                                                Id = child.Id,
                                                FirstName = child.FirstName,
                                                LastName = child.LastName,
                                                Nickname = child.Nickname,
                                                Gender = child.Gender,
                                                DateOfBirth = child.DateOfBirth,
                                                Height = child.Height,
                                                Weight = child.Weight,
                                                BloodType = child.BloodType
                                            })
                                            .ToList()
                                    }
                                    : null
                        }
                })
                .FirstOrDefaultAsync();
        }
    }
}
