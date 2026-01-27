using Rafiq.Domain.Entities.Common;
using System;
using System.Collections.Generic;

namespace Rafiq.Domain.Entities.Medical.Surveys
{
    public class SurveyDefinition : BaseEntity
    {
        public string TitleEn { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<SurveyQuestion> SurveyQuestions { get; set; } = new List<SurveyQuestion>();
        public ICollection<SurveyResponse> SurveyResponses { get; set; } = new List<SurveyResponse>();
    }
}
