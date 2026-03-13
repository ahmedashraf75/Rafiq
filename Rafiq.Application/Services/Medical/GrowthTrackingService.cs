using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.Medical
{
    public class GrowthTrackingService : IGrowthTrackingService
    {
        private readonly IChildRepository _childRepository;
        private readonly IGrowthRecordRepository _growthRecordRepository;
        private readonly IGrowthStandardsProvider _growthStandardsProvider;
        private readonly IGrowthAnalysisEngine _growthAnalysisEngine;
        private readonly IGrowthTrendAnalyzer _growthTrendAnalyzer;
        private readonly IGrowthInsightGenerator _growthInsightGenerator;
        private readonly IGrowthChartDataBuilder _growthChartDataBuilder;

        public GrowthTrackingService(
            IChildRepository childRepository,
            IGrowthRecordRepository growthRecordRepository,
            IGrowthStandardsProvider growthStandardsProvider,
            IGrowthAnalysisEngine growthAnalysisEngine,
            IGrowthTrendAnalyzer growthTrendAnalyzer,
            IGrowthInsightGenerator growthInsightGenerator,
            IGrowthChartDataBuilder growthChartDataBuilder)
        {
            _childRepository = childRepository;
            _growthRecordRepository = growthRecordRepository;
            _growthStandardsProvider = growthStandardsProvider;
            _growthAnalysisEngine = growthAnalysisEngine;
            _growthTrendAnalyzer = growthTrendAnalyzer;
            _growthInsightGenerator = growthInsightGenerator;
            _growthChartDataBuilder = growthChartDataBuilder;
        }

        public async Task<GrowthRecordResponseDto> AddGrowthRecordAsync(CreateGrowthRecordDto dto)
        {
            if (dto.ChildId == null || dto.ChildId == Guid.Empty)
            {
                throw new ArgumentException("ChildId is required.");
            }

            if (!dto.MeasurementDate.HasValue || dto.MeasurementDate.Value == default)
            {
                throw new ArgumentException("Measurement date is required.");
            }

            if (!dto.WeightKg.HasValue)
            {
                throw new ArgumentException("Weight is required.");
            }

            if (!dto.HeightCm.HasValue)
            {
                throw new ArgumentException("Height is required.");
            }

            var measurementDate = dto.MeasurementDate.Value;
            var weightKg = dto.WeightKg.Value;
            var heightCm = dto.HeightCm.Value;

            if (measurementDate.Date > DateTime.UtcNow.Date)
            {
                throw new ArgumentException("Measurement date cannot be in the future.");
            }

            var child = await _childRepository.GetByIdAsync(dto.ChildId.Value);
            if (child == null)
            {
                throw new KeyNotFoundException("Child not found.");
            }

            var ageInMonths = CalculateAgeInMonths(child.DateOfBirth, measurementDate);
            if (ageInMonths < 0)
            {
                throw new ArgumentException("Measurement date cannot be before the child date of birth.");
            }
            // Analyze weight and height using the growth analysis engine
            // This will return percentiles, z-scores, and range status based on the growth standards
            // z score means how many standard deviations a measurement is from the median of the reference population.
            // Percentile indicates the percentage of the reference population that falls below a particular measurement.
            //weightAssessment will analyze the weight for age metric based
            //will return an assessment object that includes the percentile, z-score, and range status (e.g., underweight, healthy, overweight)
            //based on the child's gender and age in months, and the weight measurement provided.
            // these analysis done using the growth standards data that is provided by the IGrowthStandardsProvider,
            // which contains the reference data for different
            // growth metrics (weight-for-age, height-for-age) across different ages  and genders.
            // The growth analysis engine uses this data to calculate the percentile and z-score for the given measurement,
            // and determine the range status based on predefined thresholds.

            var weightAssessment = _growthAnalysisEngine.AnalyzeMetric(GrowthMetricType.WeightForAge,child.Gender,ageInMonths, weightKg);

            var heightAssessment = _growthAnalysisEngine.AnalyzeMetric(GrowthMetricType.HeightForAge,child.Gender,ageInMonths, heightCm);

            var overallStatus = DetermineOverallStatus(weightAssessment.RangeStatus, heightAssessment.RangeStatus);

            var growthRecord = new GrowthRecord
            {
                ChildID = dto.ChildId.Value,
                DateMeasured = measurementDate,
                WeightKg = weightKg,
                HeightCm = heightCm,
                WeightPercentile = weightAssessment.Percentile,
                HeightPercentile = heightAssessment.Percentile,
                HealthStatus = overallStatus,
                RawApiResponse = BuildRawAnalysisPayload(weightAssessment, heightAssessment)
            };

            await _growthRecordRepository.AddAsync(growthRecord);
            await _growthRecordRepository.SaveChangesAsync();

            var response = new GrowthRecordResponseDto
            {
                Id = growthRecord.Id,
                ChildId = dto.ChildId.Value,
                MeasurementDate = measurementDate,
                AgeInMonths = Math.Round(ageInMonths, 2),
                WeightKg = weightKg,
                HeightCm = heightCm,
                WeightAssessment = weightAssessment,
                HeightAssessment = heightAssessment,
                OverallStatus = overallStatus,
                StandardUsed = _growthStandardsProvider.StandardName
            };

            response.Insights = _growthInsightGenerator.GenerateRecordInsights(response);

            return response;
        }

        public async Task<GrowthDashboardResponseDto?> GetGrowthDashboardAsync(Guid childId)
        {
            var child = await _childRepository.GetByIdAsync(childId);
            if (child == null)
            {
                return null;
            }

            var growthRecords = await _growthRecordRepository.GetByChildIdAsync(childId);
            var mappedRecords = growthRecords
                .Select(record => MapRecord(child, record))
                .OrderBy(r => r.MeasurementDate)
                .ToList();

            var trend = _growthTrendAnalyzer.AnalyzeTrend(mappedRecords);
            var latestRecord = mappedRecords.LastOrDefault();
            var insights = _growthInsightGenerator.GenerateDashboardInsights(latestRecord, trend);
            var chartData = _growthChartDataBuilder.BuildChartData(child.Gender, mappedRecords);

            return new GrowthDashboardResponseDto
            {
                ChildId = child.Id,
                DateOfBirth = child.DateOfBirth,
                Gender = child.Gender,
                StandardUsed = _growthStandardsProvider.StandardName,
                LatestRecord = latestRecord,
                Records = mappedRecords,
                Trend = trend,
                ChartData = chartData,
                Insights = insights
            };
        }

        private GrowthRecordResponseDto MapRecord(Child child, GrowthRecord record)
        {
            var ageInMonths = CalculateAgeInMonths(child.DateOfBirth, record.DateMeasured);
            var weightValue = record.WeightKg ?? 0;
            var heightValue = record.HeightCm ?? 0;

            var weightAssessment = _growthAnalysisEngine.AnalyzeMetric(
                GrowthMetricType.WeightForAge,
                child.Gender,
                ageInMonths,
                weightValue);

            var heightAssessment = _growthAnalysisEngine.AnalyzeMetric(
                GrowthMetricType.HeightForAge,
                child.Gender,
                ageInMonths,
                heightValue);

            var response = new GrowthRecordResponseDto
            {
                Id = record.Id,
                ChildId = record.ChildID,
                MeasurementDate = record.DateMeasured,
                AgeInMonths = Math.Round(ageInMonths, 2),
                WeightKg = weightValue,
                HeightCm = heightValue,
                WeightAssessment = weightAssessment,
                HeightAssessment = heightAssessment,
                OverallStatus = DetermineOverallStatus(weightAssessment.RangeStatus, heightAssessment.RangeStatus),
                StandardUsed = _growthStandardsProvider.StandardName
            };

            response.Insights = _growthInsightGenerator.GenerateRecordInsights(response);
            return response;
        }

        private static string BuildRawAnalysisPayload(GrowthMetricAssessmentDto weight, GrowthMetricAssessmentDto height)
        {
            return JsonSerializer.Serialize(new
            {
                weightPercentile = weight.Percentile,
                weightZScore = weight.ZScore,
                heightPercentile = height.Percentile,
                heightZScore = height.ZScore,
                computedAtUtc = DateTime.UtcNow
            });
        }

        private static double CalculateAgeInMonths(DateTime dateOfBirth, DateTime measurementDate)
        {
            var totalDays = (measurementDate.Date - dateOfBirth.Date).TotalDays;
            return totalDays / 30.4375;
        }

        private static string DetermineOverallStatus(string weightStatus, string heightStatus)
        {
            var statuses = new[] { weightStatus, heightStatus };
            if (statuses.Any(s => s == "UnderExpectedRange"))
            {
                return "UnderExpectedRange";
            }

            if (statuses.Any(s => s == "AboveExpectedRange"))
            {
                return "AboveExpectedRange";
            }

            if (statuses.All(s => s == "HealthyRange"))
            {
                return "HealthyRange";
            }

            return "InsufficientData";
        }
    }
}
