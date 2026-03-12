using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rafiq.Application.Services.Medical
{
    public class GrowthChartDataBuilder : IGrowthChartDataBuilder
    {
        private readonly IGrowthStandardsProvider _growthStandardsProvider;

        public GrowthChartDataBuilder(IGrowthStandardsProvider growthStandardsProvider)
        {
            _growthStandardsProvider = growthStandardsProvider;
        }

        public GrowthChartDataResponseDto BuildChartData(ChildGender gender, IReadOnlyList<GrowthRecordResponseDto> records)
        {
            var chartData = new GrowthChartDataResponseDto();

            chartData.Observations = records
                .OrderBy(r => r.MeasurementDate)
                .Select(r => new GrowthChartPointDto
                {
                    MeasurementDate = r.MeasurementDate,
                    AgeInMonths = Math.Round(r.AgeInMonths, 2),
                    HeightCm = r.HeightCm,
                    WeightKg = r.WeightKg
                })
                .ToList();

            var maxObservedAge = records.Count == 0 ? 24 : records.Max(r => r.AgeInMonths);
            var endAge = Math.Max(24, Math.Ceiling(maxObservedAge + 2));

            chartData.WeightCurves = BuildMetricCurves(GrowthMetricType.WeightForAge, gender, endAge);
            chartData.HeightCurves = BuildMetricCurves(GrowthMetricType.HeightForAge, gender, endAge);

            return chartData;
        }

        private List<GrowthReferenceCurveDto> BuildMetricCurves(GrowthMetricType metricType, ChildGender gender, double endAge)
        {
            var referencePoints = _growthStandardsProvider.GetReferenceSeries(metricType, gender, 0, endAge, 1.0);

            return new List<GrowthReferenceCurveDto>
            {
                BuildCurve("P3", referencePoints, p => p.P3),
                BuildCurve("P50", referencePoints, p => p.P50),
                BuildCurve("P97", referencePoints, p => p.P97)
            };
        }

        private static GrowthReferenceCurveDto BuildCurve(string label, IEnumerable<GrowthReferencePointDto> points, Func<GrowthReferencePointDto, double> selector)
        {
            return new GrowthReferenceCurveDto
            {
                Label = label,
                Points = points.Select(p => new GrowthCurvePointDto
                {
                    AgeInMonths = Math.Round(p.AgeInMonths, 2),
                    Value = Math.Round(selector(p), 2)
                }).ToList()
            };
        }
    }
}
