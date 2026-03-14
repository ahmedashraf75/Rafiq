using Microsoft.AspNetCore.Identity;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Users;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.Users
{
    public class MotherProfileService : IMotherProfileService
    {
        private readonly IFatherProfileRepository _fatherProfileRepo;
        private readonly IChildRepository _childRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public MotherProfileService(IFatherProfileRepository fatherProfileRepo, IChildRepository childRepo, UserManager<ApplicationUser> userManager)
        {
            _fatherProfileRepo = fatherProfileRepo;
            _childRepo = childRepo;
            _userManager = userManager;
        }

        public async Task<bool> LinkFatherByEmailAsync(Guid motherId, string fatherEmail)
        {
            var fatherUser = await _userManager.FindByEmailAsync(fatherEmail);
            if (fatherUser == null)
            {
                return false;
            }

            var fatherProfile = await _fatherProfileRepo.GetByUserIdAsync(fatherUser.Id);
            if (fatherProfile == null)
            {
                return false;
            }

            fatherProfile.LinkedMotherProfileId = motherId;
            fatherProfile.PartnerEmail = fatherEmail;
            fatherProfile.IsConnectionApproved = true; 

            await _fatherProfileRepo.UpdateAsync(fatherProfile);

            return true;
        }

        public async Task<BabyProfileResponseDto> CreateBabyProfileAsync(Guid motherId, CreateBabyProfileDto dto)
        {
            if (!dto.DateOfBirth.HasValue || dto.DateOfBirth.Value == default)
            {
                throw new ArgumentException("Date of birth is required.");
            }

            if (!dto.Gender.HasValue)
            {
                throw new ArgumentException("Gender is required.");
            }

            var child = new Child
            {
                MotherProfileId = motherId,
                Nickname = dto.Nickname,
                DateOfBirth = dto.DateOfBirth.Value,
                Height = dto.Height,
                Weight = dto.Weight,
                Gender = dto.Gender.Value,
                FirstName = dto.Nickname,
                LastName = dto.Nickname
            };

            await _childRepo.AddAsync(child);

            return new BabyProfileResponseDto
            {
                Id = child.Id,
                Nickname = child.Nickname ?? "",
                DateOfBirth = child.DateOfBirth,
                Height = child.Height,
                Weight = child.Weight,
                Gender = child.Gender
            };
        }

        public async Task<List<BabyProfileResponseDto>> GetMyChildrenAsync(Guid motherId)
        {
            var children = await _childRepo.GetByMotherIdAsync(motherId);

            return children.Select(child => new BabyProfileResponseDto
            {
                Id = child.Id,
                Nickname = child.Nickname ?? "",
                DateOfBirth = child.DateOfBirth,
                Height = child.Height,
                Weight = child.Weight,
                Gender = child.Gender
            }).ToList();
        }

        public async Task<bool> EditProfileAsync(Guid motherId, EditMotherProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(motherId.ToString());
            if (user == null) return false;

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.UserName = dto.Email; // Keep UserName and Email in sync
            user.DateOfBirth = dto.DateOfBirth;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeleteAccountAsync(Guid motherId)
        {
            var user = await _userManager.FindByIdAsync(motherId.ToString());
            if (user == null) return false;

            user.IsDeleted = true; // Soft delete
            user.IsActive = false;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }
    }
}
