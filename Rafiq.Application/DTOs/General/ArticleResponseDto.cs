using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Application.DTOs.General
{
    /// <summary>
    /// DTO returned by the API for any article (pregnancy or postpartum).
    /// </summary>
    public class ArticleResponseDto
    {
        public Guid Id { get; set; }

        // Bilingual titles
        public string TitleEn { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;

        // Bilingual summaries (short teaser)
        public string SummaryEn { get; set; } = string.Empty;
        public string SummaryAr { get; set; } = string.Empty;

        // Bilingual full content
        public string ContentEn { get; set; } = string.Empty;
        public string ContentAr { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Category tag, e.g. "Nutrition", "Exercise", "Mental Health", "Depression", "Recovery"
        /// </summary>
        public string Category { get; set; } = string.Empty;

        public int ReadTimeMinutes { get; set; }

        /// <summary>
        /// True when this is a pregnancy article (false = postpartum article).
        /// </summary>
        public bool IsPregnancyArticle { get; set; }

        /// <summary>
        /// Trimester number (1, 2, or 3). Null means the article is relevant for all trimesters.
        /// </summary>
        public int? TargetTrimester { get; set; }

        /// <summary>
        /// Risk level for postpartum articles (null = safe for everyone).
        /// </summary>
        public string? TargetRiskLevel { get; set; }

        public bool IsGeneral { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
