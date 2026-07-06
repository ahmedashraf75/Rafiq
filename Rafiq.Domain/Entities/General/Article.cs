using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.General
{
    public class Article:BaseEntity
    {
        public string TitleEn { get; set; } = string.Empty; // "5 Signs of Postpartum Depression"
        public string TitleAr { get; set; } = string.Empty; // "٥ علامات لاكتئاب ما بعد الولادة"



        public string ContentEn { get; set; } = string.Empty;
        public string ContentAr { get; set; } = string.Empty;

        public string SummaryEn { get; set; } = string.Empty;
        public string SummaryAr { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
        // This helps you filter: "Show me only Depression articles" عشان افلتر ياقلبي 
        public string Category { get; set; } = string.Empty;
        // Depression, Recovery, Lifestyle, BabyCare.

        // Optional: Estimate reading time so she knows if she has time
        public int ReadTimeMinutes { get; set; }
        public bool IsGeneral { get; set; }
        // ركز ياقلبي لو مش جينرال هيكون مرتبط بالسيرفاي 


        // Values from survey could be: "Normal", "Moderate", "High Risk".
        // If this is NULL, it means the article is safe for EVERYONE.
        public string? TargetRiskLevel { get; set; }
        public bool IsActive { get; set; } = true;

        // Pregnancy articles: set this to true to distinguish from postpartum articles
        public bool IsPregnancyArticle { get; set; } = false;

        // If set, article targets a specific pregnancy trimester (null = relevant for all)
        public Trimester? TargetTrimester { get; set; }

    }
}
