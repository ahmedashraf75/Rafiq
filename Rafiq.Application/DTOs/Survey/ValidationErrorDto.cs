using System;

namespace Rafiq.Application.DTOs.Survey
{
    /// <summary>
    /// Response DTO when frequency validation fails (7-day rule)
    /// </summary>
    public class ValidationErrorDto
    {
        public string ErrorCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime LastSubmissionCreatedAt { get; set; }
        public DateTime NextAllowedDate { get; set; }
        public int DaysRemaining { get; set; }
        public double HoursRemaining { get; set; }
    }
}
