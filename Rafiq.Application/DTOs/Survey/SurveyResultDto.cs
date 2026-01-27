using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Application.DTOs.Survey
{
    /// <summary>
    /// Response DTO after processing survey submission
    /// </summary>
    public class SurveyResultDto
    {
        public Guid ResponseId { get; set; }
        public int TotalScore { get; set; }
        public RiskLevel RiskLevel { get; set; }
        public string ColorCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Advice { get; set; } = string.Empty;
        public bool HasEmergencyFlag { get; set; }
        public string? EmergencyMessage { get; set; }
        public DateTime TakenDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime NextSurveyDate { get; set; }
    }
}
