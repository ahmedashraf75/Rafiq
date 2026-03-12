using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Rafiq.Application.Services.Medical
{
    /// <summary>
    /// CDC growth chart LMS datasets (2000 CDC Growth Charts) loader.
    /// Source files used:
    /// - https://www.cdc.gov/growthcharts/data/zscore/wtageinf.csv
    /// - https://www.cdc.gov/growthcharts/data/zscore/lenageinf.csv
    /// - https://www.cdc.gov/growthcharts/data/zscore/wtage.csv
    /// - https://www.cdc.gov/growthcharts/data/zscore/statage.csv
    /// Z-score formula is the CDC LMS method.
    /// </summary>
    public class CdcGrowthStandardsProvider : IGrowthStandardsProvider
    {
        private const string WeightInfFile = "wtageinf.csv";
        private const string LengthInfFile = "lenageinf.csv";
        private const string WeightOlderFile = "wtage.csv";
        private const string HeightOlderFile = "statage.csv";

        private static readonly Lazy<CdcGrowthDataset> DatasetLazy = new Lazy<CdcGrowthDataset>(LoadDataset);

        public string StandardName => "CDC 2000 Growth Charts (LMS)";

        public GrowthReferencePointDto? GetReferencePoint(GrowthMetricType metricType, ChildGender gender, double ageInMonths)
        {
            var rows = GetMetricRows(metricType, gender, ageInMonths);
            if (rows.Count == 0)
            {
                return null;
            }

            if (ageInMonths < rows[0].AgeInMonths || ageInMonths > rows[^1].AgeInMonths)
            {
                return null;
            }

            var exact = rows.FirstOrDefault(r => Math.Abs(r.AgeInMonths - ageInMonths) < 0.0001);
            if (exact != null)
            {
                return ToReferencePoint(exact);
            }

            var upperIndex = rows.FindIndex(r => r.AgeInMonths > ageInMonths);
            if (upperIndex <= 0)
            {
                return ToReferencePoint(rows[0]);
            }

            var lower = rows[upperIndex - 1];
            var upper = rows[upperIndex];
            var span = upper.AgeInMonths - lower.AgeInMonths;
            if (span <= 0)
            {
                return ToReferencePoint(lower);
            }

            var ratio = (ageInMonths - lower.AgeInMonths) / span;
            return Interpolate(lower, upper, ageInMonths, ratio);
        }

        public List<GrowthReferencePointDto> GetReferenceSeries(GrowthMetricType metricType, ChildGender gender, double startAgeInMonths, double endAgeInMonths, double stepInMonths)
        {
            var points = new List<GrowthReferencePointDto>();
            if (stepInMonths <= 0)
            {
                return points;
            }

            var start = Math.Max(0, startAgeInMonths);
            var end = Math.Max(start, endAgeInMonths);

            for (var age = start; age <= end + 0.0001; age += stepInMonths)
            {
                var point = GetReferencePoint(metricType, gender, age);
                if (point != null)
                {
                    points.Add(point);
                }
            }

            return points;
        }

        private static GrowthReferencePointDto Interpolate(CdcGrowthRow lower, CdcGrowthRow upper, double ageInMonths, double ratio)
        {
            return new GrowthReferencePointDto
            {
                AgeInMonths = ageInMonths,
                L = Lerp(lower.L, upper.L, ratio),
                M = Lerp(lower.M, upper.M, ratio),
                S = Lerp(lower.S, upper.S, ratio),
                P3 = Lerp(lower.P3, upper.P3, ratio),
                P50 = Lerp(lower.P50, upper.P50, ratio),
                P97 = Lerp(lower.P97, upper.P97, ratio)
            };
        }

        private static double Lerp(double start, double end, double ratio)
        {
            return start + (end - start) * ratio;
        }

        private static GrowthReferencePointDto ToReferencePoint(CdcGrowthRow row)
        {
            return new GrowthReferencePointDto
            {
                AgeInMonths = row.AgeInMonths,
                L = row.L,
                M = row.M,
                S = row.S,
                P3 = row.P3,
                P50 = row.P50,
                P97 = row.P97
            };
        }

        private static List<CdcGrowthRow> LoadCsvRows(string filePath)
        {
            var rows = new List<CdcGrowthRow>();
            var lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
            {
                return rows;
            }

            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var parts = line.Split(',', StringSplitOptions.TrimEntries);
                if (parts.Length < 13)
                {
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var sexCode))
                {
                    continue;
                }

                if (!double.TryParse(parts[1], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var ageInMonths) ||
                    !double.TryParse(parts[2], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var lValue) ||
                    !double.TryParse(parts[3], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var mValue) ||
                    !double.TryParse(parts[4], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var sValue) ||
                    !double.TryParse(parts[5], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var p3) ||
                    !double.TryParse(parts[9], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var p50) ||
                    !double.TryParse(parts[12], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var p97))
                {
                    continue;
                }

                rows.Add(new CdcGrowthRow
                {
                    SexCode = sexCode,
                    AgeInMonths = ageInMonths,
                    L = lValue,
                    M = mValue,
                    S = sValue,
                    P3 = p3,
                    P50 = p50,
                    P97 = p97
                });
            }

            return rows.OrderBy(r => r.SexCode).ThenBy(r => r.AgeInMonths).ToList();
        }

        private List<CdcGrowthRow> GetMetricRows(GrowthMetricType metricType, ChildGender gender, double ageInMonths)
        {
            var dataset = DatasetLazy.Value;
            var sexCode = MapGenderToSexCode(gender);

            return metricType switch
            {
                GrowthMetricType.WeightForAge when ageInMonths <= 36 => sexCode == 1 ? dataset.WeightInfBoys : dataset.WeightInfGirls,
                GrowthMetricType.WeightForAge => sexCode == 1 ? dataset.WeightBoys : dataset.WeightGirls,
                GrowthMetricType.HeightForAge when ageInMonths <= 36 => sexCode == 1 ? dataset.LengthInfBoys : dataset.LengthInfGirls,
                GrowthMetricType.HeightForAge => sexCode == 1 ? dataset.HeightBoys : dataset.HeightGirls,
                _ => new List<CdcGrowthRow>()
            };
        }

        private static int MapGenderToSexCode(ChildGender gender)
        {
            return gender == ChildGender.girl ? 2 : 1;
        }

        private static CdcGrowthDataset LoadDataset()
        {
            var dataFolder = LocateDataFolder();
            var weightInf = LoadCsvRows(Path.Combine(dataFolder, WeightInfFile));
            var lengthInf = LoadCsvRows(Path.Combine(dataFolder, LengthInfFile));
            var weight = LoadCsvRows(Path.Combine(dataFolder, WeightOlderFile));
            var stature = LoadCsvRows(Path.Combine(dataFolder, HeightOlderFile));

            return new CdcGrowthDataset
            {
                WeightInfBoys = weightInf.Where(r => r.SexCode == 1).OrderBy(r => r.AgeInMonths).ToList(),
                WeightInfGirls = weightInf.Where(r => r.SexCode == 2).OrderBy(r => r.AgeInMonths).ToList(),
                LengthInfBoys = lengthInf.Where(r => r.SexCode == 1).OrderBy(r => r.AgeInMonths).ToList(),
                LengthInfGirls = lengthInf.Where(r => r.SexCode == 2).OrderBy(r => r.AgeInMonths).ToList(),
                WeightBoys = weight.Where(r => r.SexCode == 1).OrderBy(r => r.AgeInMonths).ToList(),
                WeightGirls = weight.Where(r => r.SexCode == 2).OrderBy(r => r.AgeInMonths).ToList(),
                HeightBoys = stature.Where(r => r.SexCode == 1).OrderBy(r => r.AgeInMonths).ToList(),
                HeightGirls = stature.Where(r => r.SexCode == 2).OrderBy(r => r.AgeInMonths).ToList()
            };
        }

        private static string LocateDataFolder()
        {
            var fileSet = new[] { WeightInfFile, LengthInfFile, WeightOlderFile, HeightOlderFile };
            var startDirectories = new List<string>
            {
                Directory.GetCurrentDirectory(),
                AppContext.BaseDirectory
            };

            foreach (var startDirectory in startDirectories.Distinct())
            {
                var directory = new DirectoryInfo(startDirectory);
                while (directory != null)
                {
                    var candidate = Path.Combine(directory.FullName, "Docs", "growth-standards");
                    if (fileSet.All(file => File.Exists(Path.Combine(candidate, file))))
                    {
                        return candidate;
                    }

                    directory = directory.Parent;
                }
            }

            throw new DirectoryNotFoundException("CDC growth standards CSV files were not found in Docs/growth-standards.");
        }

        private class CdcGrowthDataset
        {
            public List<CdcGrowthRow> WeightInfBoys { get; set; } = new List<CdcGrowthRow>();
            public List<CdcGrowthRow> WeightInfGirls { get; set; } = new List<CdcGrowthRow>();
            public List<CdcGrowthRow> LengthInfBoys { get; set; } = new List<CdcGrowthRow>();
            public List<CdcGrowthRow> LengthInfGirls { get; set; } = new List<CdcGrowthRow>();
            public List<CdcGrowthRow> WeightBoys { get; set; } = new List<CdcGrowthRow>();
            public List<CdcGrowthRow> WeightGirls { get; set; } = new List<CdcGrowthRow>();
            public List<CdcGrowthRow> HeightBoys { get; set; } = new List<CdcGrowthRow>();
            public List<CdcGrowthRow> HeightGirls { get; set; } = new List<CdcGrowthRow>();
        }

        private class CdcGrowthRow
        {
            public int SexCode { get; set; }
            public double AgeInMonths { get; set; }
            public double L { get; set; }
            public double M { get; set; }
            public double S { get; set; }
            public double P3 { get; set; }
            public double P50 { get; set; }
            public double P97 { get; set; }
        }
    }
}
