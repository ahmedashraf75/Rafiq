using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using System.Collections.Generic;
using System.Globalization;

namespace Rafiq.Application.Services.Medical
{
    public class GrowthInsightGenerator : IGrowthInsightGenerator
    {
        public List<string> GenerateRecordInsights(GrowthRecordResponseDto record)
        {
            var insights = new List<string>
            {
                BuildMetricInsight("Weight", record.WeightAssessment),
                BuildMetricInsight("Height", record.HeightAssessment)
            };

            return insights;
        }

        public List<string> GenerateDashboardInsights(GrowthRecordResponseDto? latestRecord, GrowthTrendResponseDto trend)
        {
            var insights = new List<string>();

            if (latestRecord != null)
            {
                insights.AddRange(GenerateRecordInsights(latestRecord));
            }

            insights.Add(BuildTrendInsight("Weight", trend.WeightTrend));
            insights.Add(BuildTrendInsight("Height", trend.HeightTrend));

            return insights;
        }

        private static string BuildMetricInsight(string metricName, GrowthMetricAssessmentDto assessment)
        {
            if (assessment.Percentile == null)
            {
                return $"{metricName} percentile could not be calculated with the available age range.";
            }

            var percentileText = assessment.Percentile.Value.ToString("0.0", CultureInfo.InvariantCulture);

            return assessment.RangeStatus switch
            {
                "UnderExpectedRange" => $"{metricName} is below the expected range (about {percentileText}th percentile).",
                "AboveExpectedRange" => $"{metricName} is above the expected range (about {percentileText}th percentile).",
                _ => $"{metricName} is within the healthy range (about {percentileText}th percentile)."
            };
        }

        private static string BuildTrendInsight(string metricName, string trend)
        {
            return trend switch
            {
                "HealthySteadyGrowth" => $"{metricName} trend looks steady over time.",
                "SlowerThanExpected" => $"{metricName} growth trend is slower than expected.",
                "RapidGrowth" => $"{metricName} growth trend is rising faster than expected.",
                _ => $"{metricName} trend needs more records to evaluate reliably."
            };
        }
    }
}
