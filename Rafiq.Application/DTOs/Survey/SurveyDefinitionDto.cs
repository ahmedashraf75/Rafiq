using System;
using System.Collections.Generic;

namespace Rafiq.Application.DTOs.Survey
{
    /// <summary>
    /// Response DTO for fetching the survey with localized content
    /// </summary>
    public class SurveyDefinitionDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<QuestionDto> Questions { get; set; } = new List<QuestionDto>();
    }
}
