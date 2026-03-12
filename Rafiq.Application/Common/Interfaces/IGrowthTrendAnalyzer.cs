using Rafiq.Application.DTOs.Medical;
using System.Collections.Generic;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IGrowthTrendAnalyzer
    {
        GrowthTrendResponseDto AnalyzeTrend(IReadOnlyList<GrowthRecordResponseDto> records);
    }
}
