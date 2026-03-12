using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Application.Services.Medical
{
    public class GrowthAnalysisEngine : IGrowthAnalysisEngine
    {
        private const double UnderRangeZScore = -2.0;
        private const double AboveRangeZScore = 2.0;

        private readonly IGrowthStandardsProvider _growthStandardsProvider;

        public GrowthAnalysisEngine(IGrowthStandardsProvider growthStandardsProvider)
        {
            _growthStandardsProvider = growthStandardsProvider;
        }

        public GrowthMetricAssessmentDto AnalyzeMetric(GrowthMetricType metricType, ChildGender gender, double ageInMonths, double value)
        {
            var assessment = new GrowthMetricAssessmentDto
            {
                MetricType = metricType,
                Value = value,
                AgeInMonths = ageInMonths
            };

            var reference = _growthStandardsProvider.GetReferencePoint(metricType, gender, ageInMonths);
            if (reference == null || value <= 0)
            {
                return assessment;
            }

            var zScore = CalculateZScore(value, reference);
            var percentile = CalculatePercentile(zScore);

            assessment.ExpectedMedian = reference.M;
            assessment.ZScore = Math.Round(zScore, 2);
            assessment.Percentile = Math.Round(percentile, 2);
            assessment.RangeStatus = DetermineRangeStatus(zScore);

            return assessment;
        }

        private static double CalculateZScore(double observedValue, GrowthReferencePointDto reference)
        {
            if (Math.Abs(reference.L) < 0.0000001)
            {
                return Math.Log(observedValue / reference.M) / reference.S;
            }

            return (Math.Pow(observedValue / reference.M, reference.L) - 1) / (reference.L * reference.S);
        }

        private static double CalculatePercentile(double zScore)
        {
            var cdf = 0.5 * (1.0 + ErfApproximation(zScore / Math.Sqrt(2.0)));
            return Math.Clamp(cdf * 100.0, 0, 100);
        }

        private static double ErfApproximation(double x)
        {
            // Abramowitz and Stegun approximation, formula 7.1.26
            const double a1 = 0.254829592;
            const double a2 = -0.284496736;
            const double a3 = 1.421413741;
            const double a4 = -1.453152027;
            const double a5 = 1.061405429;
            const double p = 0.3275911;

            var sign = x < 0 ? -1.0 : 1.0;
            var absoluteX = Math.Abs(x);
            var t = 1.0 / (1.0 + p * absoluteX);

            var y = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.Exp(-absoluteX * absoluteX);
            return sign * y;
        }

        private static string DetermineRangeStatus(double zScore)
        {
            if (zScore < UnderRangeZScore)
            {
                return "UnderExpectedRange";
            }

            if (zScore > AboveRangeZScore)
            {
                return "AboveExpectedRange";
            }

            return "HealthyRange";
        }
    }
}
