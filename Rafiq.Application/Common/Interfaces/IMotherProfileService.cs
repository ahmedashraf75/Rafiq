using Rafiq.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IMotherProfileService
    {
        Task<bool> LinkFatherByEmailAsync(Guid motherId, string fatherEmail);
        Task<BabyProfileResponseDto> CreateBabyProfileAsync(Guid motherId, CreateBabyProfileDto dto);
        Task<bool> EditProfileAsync(Guid motherId, EditMotherProfileDto dto);
        Task<bool> DeleteAccountAsync(Guid motherId);
        Task<List<BabyProfileResponseDto>> GetMyChildrenAsync(Guid motherId);
    }
}
