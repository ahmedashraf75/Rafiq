using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Enums;
using System.Collections.Generic;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IGrowthChartDataBuilder
    {
        GrowthChartDataResponseDto BuildChartData(ChildGender gender, IReadOnlyList<GrowthRecordResponseDto> records);
    }
}
