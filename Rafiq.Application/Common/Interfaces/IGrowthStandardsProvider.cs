using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Enums;
using System.Collections.Generic;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IGrowthStandardsProvider
    {
        string StandardName { get; }
        GrowthReferencePointDto? GetReferencePoint(GrowthMetricType metricType, ChildGender gender, double ageInMonths);
        List<GrowthReferencePointDto> GetReferenceSeries(GrowthMetricType metricType, ChildGender gender, double startAgeInMonths, double endAgeInMonths, double stepInMonths);
    }
}
