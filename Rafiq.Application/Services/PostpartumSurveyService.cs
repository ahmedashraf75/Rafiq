using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Rafiq.Application.Services
{
    public class PostpartumSurveyService : IPostpartumSurveyService
    {

        public async Task<PostpartumSurvey> ProcessSurveyAsync(List<int> answers, Guid motherId)
        {
            int totalScore = 0;
            for (int i = 0; i < answers.Count; i++)
            {
                int buttonClicked = answers[i];
                int pointsForThisQuestion = 0;
                if (i == 0 || i == 1 || i == 3)
                {
                    pointsForThisQuestion = buttonClicked;
                }
                else
                {
                    pointsForThisQuestion = 3 - buttonClicked;
                }
                totalScore += pointsForThisQuestion;
            }
            string riskLevel = DetermineRiskLevel(totalScore, answers[9]);
            var surveyRecord = new PostpartumSurvey
            {
                MotherProfileId = motherId,
                TakenDate = DateTime.UtcNow,
                TotalScore = totalScore,
                RiskLevel = riskLevel,
                AnswersJson = JsonSerializer.Serialize(answers) // Converts [1,0,3...] to a string
            };
            return surveyRecord;
        }
        private string DetermineRiskLevel(int totalScore, int question10Answer)
        {
            if (question10Answer > 0)
            {
                return "High Risk - Urgent Attention Needed";
            }

            // Standard EPDS scoring brackets
            if (totalScore >= 13)
            {
                return "High Risk - Possible Depression";
            }
            else if (totalScore >= 10)
            {
                return "Moderate Risk";
            }
            else
            {
                return "Normal - Low Risk";
            }
        }
    }
}
