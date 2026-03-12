using Rafiq.Application.DTOs.Medical;
using System;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IGrowthTrackingService
    {
        Task<GrowthRecordResponseDto> AddGrowthRecordAsync(CreateGrowthRecordDto dto);
        Task<GrowthDashboardResponseDto?> GetGrowthDashboardAsync(Guid childId);
    }
}
