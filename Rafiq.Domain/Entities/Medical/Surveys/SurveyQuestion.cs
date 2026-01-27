using Rafiq.Domain.Entities.Common;
using System;

namespace Rafiq.Domain.Entities.Medical.Surveys
{
    public class SurveyQuestion : BaseEntity
    {
        public Guid SurveyDefinitionId { get; set; }
        public string QuestionTextEn { get; set; } = string.Empty;
        public string QuestionTextAr { get; set; } = string.Empty;
        public int QuestionOrder { get; set; }
        
        // JSON serialized arrays of options (4 options per question, index = score)
        public string OptionsEnJson { get; set; } = string.Empty;
        public string OptionsArJson { get; set; } = string.Empty;
        
        // Flag for critical questions (e.g., Q10 about suicidal ideation)
        public bool IsCritical { get; set; } = false;

        // Navigation property
        public SurveyDefinition SurveyDefinition { get; set; } = null!;
    }
}
