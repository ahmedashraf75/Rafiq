using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rafiq.Application.Services
{
    public class PostpartumSurveyService : IPostpartumSurveyService
    {
        private readonly IFatherProfileRepository _fatherProfileRepository;
        private readonly INotificationService _notificationService;

        public PostpartumSurveyService(
            IFatherProfileRepository fatherProfileRepository,
            INotificationService notificationService)
        {
            _fatherProfileRepository = fatherProfileRepository;
            _notificationService = notificationService;
        }

        public async Task<PostpartumSurvey> ProcessSurveyAsync(List<int> answers, Guid motherId)
        {
            // Step 1: Calculate total score
            int totalScore = 0;
            for (int i = 0; i < answers.Count; i++)
            {
                int buttonClicked = answers[i];
                int pointsForThisQuestion;

                // Questions 1, 2, and 4 (index 0, 1, 3) are scored normally
                if (i == 0 || i == 1 || i == 3)
                {
                    pointsForThisQuestion = buttonClicked;
                }
                else
                {
                    // All other questions are reverse-scored
                    pointsForThisQuestion = 3 - buttonClicked;
                }
                totalScore += pointsForThisQuestion;
            }

            // Step 2: Determine the risk level
            string riskLevel = DetermineRiskLevel(totalScore, answers[9]);

            // Step 3: Build the survey record
            var surveyRecord = new PostpartumSurvey
            {
                MotherProfileId = motherId,
                TakenDate = DateTime.UtcNow,
                TotalScore = totalScore,
                RiskLevel = riskLevel,
                AnswersJson = JsonSerializer.Serialize(answers)
            };

            // Step 4: If high-risk, notify the linked father
            bool isHighRisk = riskLevel == "High Risk - Urgent Attention Needed"
                           || riskLevel == "High Risk - Possible Depression";

            if (isHighRisk)
            {
                await NotifyLinkedFatherAsync(motherId, surveyRecord.Id);
            }

            return surveyRecord;
        }

        // -----------------------------------------------------------------------
        // Private helpers
        // -----------------------------------------------------------------------

        private string DetermineRiskLevel(int totalScore, int question10Answer)
        {
            if (question10Answer > 0)
            {
                return "High Risk - Urgent Attention Needed";
            }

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

        private async Task NotifyLinkedFatherAsync(Guid motherProfileId, Guid surveyId)
        {
            // Find the father linked to this mother (must be approved)
            var fatherProfile = await _fatherProfileRepository
                .GetByLinkedMotherProfileIdAsync(motherProfileId);

            if (fatherProfile == null)
            {
                // No linked or approved father — nothing to do
                return;
            }

            const string title = "⚠️ Important: Your Wife's Health Survey";
            const string message =
                "Your wife has just completed the postpartum mental health (EPDS) survey. " +
                "The result indicates a high-risk condition that requires your attention.\n\n" +
                "What you should do:\n" +
                "• Talk to your wife calmly and listen without judgment.\n" +
                "• Encourage her to speak with her doctor or midwife as soon as possible.\n" +
                "• Help her with daily tasks and remind her she is not alone.\n" +
                "• If you are worried about her safety, contact emergency services immediately.";

            // Send push notification to father's device (if he has a registered token)
            fatherProfile.FcmDeviceToken = "slfkdjfasld";
            if (!string.IsNullOrEmpty(fatherProfile.FcmDeviceToken))
            {
                await _notificationService.SendPushNotificationAsync(
                    fatherProfile.FcmDeviceToken, title, message);
            }

            // Always save an in-app notification record (visible inside the app)
            await _notificationService.SaveInAppNotificationAsync(
                userId: fatherProfile.UserId,
                title: title,
                message: message,
                relatedEntityType: "PostpartumSurvey",
                relatedEntityId: surveyId);
        }
    }
}
