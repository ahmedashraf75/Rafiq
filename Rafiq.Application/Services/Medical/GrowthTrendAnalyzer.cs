using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rafiq.Application.Services.Medical
{
    public class GrowthTrendAnalyzer : IGrowthTrendAnalyzer
    {
        private const double ZScoreShiftThreshold = 0.67;

        public GrowthTrendResponseDto AnalyzeTrend(IReadOnlyList<GrowthRecordResponseDto> records)
        {
            var result = new GrowthTrendResponseDto();

            if (records.Count < 2)
            {
                return result;
            }

            var ordered = records.OrderBy(r => r.MeasurementDate).ToList();
            var first = ordered.First();
            var last = ordered.Last();

            var periodMonths = Math.Max(last.AgeInMonths - first.AgeInMonths, 0);
            result.PeriodMonths = Math.Round(periodMonths, 2);

            result.WeightZScoreDelta = CalculateDelta(first.WeightAssessment.ZScore, last.WeightAssessment.ZScore);
            result.HeightZScoreDelta = CalculateDelta(first.HeightAssessment.ZScore, last.HeightAssessment.ZScore);

            result.WeightTrend = ClassifyTrend(result.WeightZScoreDelta, first.WeightKg, last.WeightKg);
            result.HeightTrend = ClassifyTrend(result.HeightZScoreDelta, first.HeightCm, last.HeightCm);
            result.OverallTrend = BuildOverallTrend(result.WeightTrend, result.HeightTrend);

            return result;
        }

        private static double? CalculateDelta(double? start, double? end)
        {
            if (start == null || end == null)
            {
                return null;
            }

            return Math.Round(end.Value - start.Value, 2);
        }

        private static string ClassifyTrend(double? zDelta, double firstValue, double lastValue)
        {
            if (zDelta == null)
            {
                return "InsufficientData";
            }

            if (lastValue < firstValue)
            {
                return "SlowerThanExpected";
            }

            if (zDelta.Value < -ZScoreShiftThreshold)
            {
                return "SlowerThanExpected";
            }

            if (zDelta.Value > ZScoreShiftThreshold)
            {
                return "RapidGrowth";
            }

            return "HealthySteadyGrowth";
        }

        private static string BuildOverallTrend(string weightTrend, string heightTrend)
        {
            var trends = new[] { weightTrend, heightTrend };
            if (trends.Any(t => t == "SlowerThanExpected"))
            {
                return "SlowerThanExpected";
            }

            if (trends.Any(t => t == "RapidGrowth"))
            {
                return "RapidGrowth";
            }

            if (trends.All(t => t == "HealthySteadyGrowth"))
            {
                return "HealthySteadyGrowth";
            }

            return "InsufficientData";
        }
    }
}
