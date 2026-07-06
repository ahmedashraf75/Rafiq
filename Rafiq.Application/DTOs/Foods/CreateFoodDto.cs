using Rafiq.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Foods
{
    /// <summary>
    /// Input DTO for creating a new food item (admin-only).
    /// </summary>
    public class CreateFoodDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string NameAr { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string DescriptionAr { get; set; } = string.Empty;

        /// <summary>
        /// Benefits of this food during pregnancy (English).
        /// </summary>
        [Required]
        public string Benefits { get; set; } = string.Empty;

        /// <summary>
        /// Benefits of this food during pregnancy (Arabic).
        /// </summary>
        [Required]
        public string BenefitsAr { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        public FoodCategory Category { get; set; }

        /// <summary>
        /// Optional trimester recommendation. Null = suitable for all trimesters.
        /// </summary>
        public Trimester? RecommendedTrimester { get; set; }
    }
}
