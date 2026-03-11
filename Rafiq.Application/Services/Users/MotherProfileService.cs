using Microsoft.AspNetCore.Identity;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Users;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Domain.Entities.Users;
using System;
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
            
            await _fatherProfileRepo.UpdateAsync(fatherProfile);

            return true;
        }

        public async Task<BabyProfileResponseDto> CreateBabyProfileAsync(Guid motherId, CreateBabyProfileDto dto)
        {
            var child = new Child
            {
                MotherProfileId = motherId,
                Nickname = dto.Nickname,
                DateOfBirth = dto.DateOfBirth,
                Height = dto.Height,
                Weight = dto.Weight,
                Gender = dto.Gender,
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
    }
}
