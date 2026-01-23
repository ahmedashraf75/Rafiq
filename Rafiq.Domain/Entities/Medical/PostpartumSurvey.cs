using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Medical
{
    public class PostpartumSurvey: BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public DateTime TakenDate { get; set; }
        public int TotalScore { get; set; }

        // The result category (e.g., "Normal", "Possible Depression", "High Risk")
        public string RiskLevel { get; set; } = string.Empty;
        public String AnswersJson { get; set; } = string.Empty;
        public Guid MotherProfileId { get; set; }
        public MotherProfile MotherProfile { get; set; } = null!;
    }
}
