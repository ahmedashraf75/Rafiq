using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Application.DTOs.Foods
{
    /// <summary>
    /// Response DTO returned by the API for food items.
    /// </summary>
    public class FoodDto
    {
        public Guid Id { get; set; }

        // Bilingual name
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;

        // Bilingual description
        public string Description { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;

        // Bilingual pregnancy benefits
        public string Benefits { get; set; } = string.Empty;
        public string BenefitsAr { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
        public FoodCategory Category { get; set; }

        /// <summary>
        /// Optional trimester recommendation. Null = suitable for all trimesters.
        /// </summary>
        public Trimester? RecommendedTrimester { get; set; }
    }
}
