using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Domain.Entities.Medical.Surveys
{
    public class SurveyResponse : BaseEntity
    {
        public Guid SurveyDefinitionId { get; set; }
        public Guid MotherProfileId { get; set; }
        
        public int TotalScore { get; set; }
        public RiskLevel RiskLevel { get; set; } = RiskLevel.Low;
        
        // This is distinct from CreatedAt (System Time) to ensure accuracy during offline sync.
        public DateTime TakenDate { get; set; }
        
        // JSON array of selected answers: [{"questionId":"guid","selectedIndex":2}, ...]
        public string SelectedAnswersJson { get; set; } = string.Empty;
        
        // Critical flag: true if Question 10 answer index != 0
        public bool HasSuicidalIdeation { get; set; } = false;

        // Navigation properties
        public SurveyDefinition SurveyDefinition { get; set; } = null!;
        public MotherProfile MotherProfile { get; set; } = null!;
    }
}
