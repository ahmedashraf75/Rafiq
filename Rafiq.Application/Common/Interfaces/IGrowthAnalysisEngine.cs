using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Enums;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IGrowthAnalysisEngine
    {
        GrowthMetricAssessmentDto AnalyzeMetric(GrowthMetricType metricType, ChildGender gender, double ageInMonths, double value);
    }
}
