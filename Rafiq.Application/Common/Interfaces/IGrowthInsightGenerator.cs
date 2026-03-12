using Rafiq.Application.DTOs.Medical;
using System.Collections.Generic;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IGrowthInsightGenerator
    {
        List<string> GenerateRecordInsights(GrowthRecordResponseDto record);
        List<string> GenerateDashboardInsights(GrowthRecordResponseDto? latestRecord, GrowthTrendResponseDto trend);
    }
}
