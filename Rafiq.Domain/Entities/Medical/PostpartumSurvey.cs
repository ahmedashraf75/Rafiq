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
        // here in answerJson , I will store the answers to the survey questions in a JSON format.
        // This allows for flexibility in handling different types of questions and answers
        // without needing to change the database schema.
        public String AnswersJson { get; set; } = string.Empty;
        public Guid MotherProfileId { get; set; }
        public MotherProfile MotherProfile { get; set; } = null!;
    }
}
