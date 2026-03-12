using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Medical
{
    public enum GrowthMetricType
    {
        WeightForAge = 0,
        HeightForAge = 1
    }

    public class CreateGrowthRecordDto
    {
        [Required]
        public Guid? ChildId { get; set; }

        [Required]
        [Range(0.1, 80)]
        public double? WeightKg { get; set; }

        [Required]
        [Range(20, 220)]
        public double? HeightCm { get; set; }

        [Required]
        public DateTime? MeasurementDate { get; set; }
    }

    public class GrowthReferencePointDto
    {
        public double AgeInMonths { get; set; }
        public double L { get; set; }
        public double M { get; set; }
        public double S { get; set; }
        public double P3 { get; set; }
        public double P50 { get; set; }
        public double P97 { get; set; }
    }

    public class GrowthMetricAssessmentDto
    {
        public GrowthMetricType MetricType { get; set; }
        public double Value { get; set; }
        public double AgeInMonths { get; set; }
        public double? ExpectedMedian { get; set; }
        public double? ZScore { get; set; }
        public double? Percentile { get; set; }
        public string RangeStatus { get; set; } = "InsufficientData";
    }

    public class GrowthRecordResponseDto
    {
        public Guid Id { get; set; }
        public Guid ChildId { get; set; }
        public DateTime MeasurementDate { get; set; }
        public double AgeInMonths { get; set; }
        public double WeightKg { get; set; }
        public double HeightCm { get; set; }
        public GrowthMetricAssessmentDto WeightAssessment { get; set; } = new GrowthMetricAssessmentDto();
        public GrowthMetricAssessmentDto HeightAssessment { get; set; } = new GrowthMetricAssessmentDto();
        public string OverallStatus { get; set; } = "InsufficientData";
        public string StandardUsed { get; set; } = string.Empty;
        public List<string> Insights { get; set; } = new List<string>();
    }

    public class GrowthTrendResponseDto
    {
        public string WeightTrend { get; set; } = "InsufficientData";
        public string HeightTrend { get; set; } = "InsufficientData";
        public string OverallTrend { get; set; } = "InsufficientData";
        public double? WeightZScoreDelta { get; set; }
        public double? HeightZScoreDelta { get; set; }
        public double? PeriodMonths { get; set; }
    }

    public class GrowthChartPointDto
    {
        public DateTime MeasurementDate { get; set; }
        public double AgeInMonths { get; set; }
        public double WeightKg { get; set; }
        public double HeightCm { get; set; }
    }

    public class GrowthCurvePointDto
    {
        public double AgeInMonths { get; set; }
        public double Value { get; set; }
    }

    public class GrowthReferenceCurveDto
    {
        public string Label { get; set; } = string.Empty;
        public List<GrowthCurvePointDto> Points { get; set; } = new List<GrowthCurvePointDto>();
    }

    public class GrowthChartDataResponseDto
    {
        public List<GrowthChartPointDto> Observations { get; set; } = new List<GrowthChartPointDto>();
        public List<GrowthReferenceCurveDto> WeightCurves { get; set; } = new List<GrowthReferenceCurveDto>();
        public List<GrowthReferenceCurveDto> HeightCurves { get; set; } = new List<GrowthReferenceCurveDto>();
    }

    public class GrowthDashboardResponseDto
    {
        public Guid ChildId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public ChildGender Gender { get; set; }
        public string StandardUsed { get; set; } = string.Empty;
        public GrowthRecordResponseDto? LatestRecord { get; set; }
        public List<GrowthRecordResponseDto> Records { get; set; } = new List<GrowthRecordResponseDto>();
        public GrowthTrendResponseDto Trend { get; set; } = new GrowthTrendResponseDto();
        public GrowthChartDataResponseDto ChartData { get; set; } = new GrowthChartDataResponseDto();
        public List<string> Insights { get; set; } = new List<string>();
    }
}
