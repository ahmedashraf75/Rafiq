using Rafiq.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.General
{
    /// <summary>
    /// Input DTO for creating a new article (admin-only).
    /// </summary>
    public class CreateArticleDto
    {
        [Required]
        public string TitleEn { get; set; } = string.Empty;

        [Required]
        public string TitleAr { get; set; } = string.Empty;

        [Required]
        public string SummaryEn { get; set; } = string.Empty;

        [Required]
        public string SummaryAr { get; set; } = string.Empty;

        [Required]
        public string ContentEn { get; set; } = string.Empty;

        [Required]
        public string ContentAr { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Category tag, e.g. "Nutrition", "Exercise", "Mental Health".
        /// </summary>
        [Required]
        public string Category { get; set; } = string.Empty;

        public int ReadTimeMinutes { get; set; }

        public bool IsGeneral { get; set; } = true;

        /// <summary>
        /// Set to true for pregnancy articles; false for postpartum articles.
        /// </summary>
        public bool IsPregnancyArticle { get; set; } = false;

        /// <summary>
        /// Target trimester (1, 2, or 3). Null = relevant for all trimesters.
        /// </summary>
        public int? TargetTrimester { get; set; }

        /// <summary>
        /// For postpartum articles: target risk level from survey. Null = safe for everyone.
        /// </summary>
        public string? TargetRiskLevel { get; set; }
    }
}
