using Microsoft.Extensions.Logging;
using Rafiq.Application.Common.Exceptions;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.Common.Resources;
using Rafiq.Application.DTOs.Survey;
using Rafiq.Domain.Entities.Medical.Surveys;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rafiq.Application.Services
{
    /// <summary>
    /// Service implementation for EPDS Survey operations
    /// </summary>
    public class SurveyService : ISurveyService
    {
        private readonly ISurveyRepository _surveyRepository;
        private readonly ILogger<SurveyService> _logger;

        public SurveyService(
            ISurveyRepository surveyRepository,
            ILogger<SurveyService> logger)
        {
            _surveyRepository = surveyRepository;
            _logger = logger;
        }

        public async Task<SurveyDefinitionDto> GetLocalizedSurveyAsync(string language)
        {
            // Normalize language
            language = NormalizeLanguage(language);

            // Get active survey with questions
            var survey = await _surveyRepository.GetActiveSurveyWithQuestionsAsync();
            if (survey == null)
            {
                throw new NotFoundException("Active EPDS survey definition");
            }

            // Map to DTO with localization
            var dto = new SurveyDefinitionDto
            {
                Id = survey.Id,
                Title = language == "ar" ? survey.TitleAr : survey.TitleEn,
                Description = survey.Description,
                Questions = survey.SurveyQuestions
                    .OrderBy(q => q.QuestionOrder)
                    .Select(q => new QuestionDto
                    {
                        Id = q.Id,
                        QuestionText = language == "ar" ? q.QuestionTextAr : q.QuestionTextEn,
                        QuestionOrder = q.QuestionOrder,
                        Options = language == "ar" 
                            ? JsonSerializer.Deserialize<List<string>>(q.OptionsArJson) ?? new List<string>()
                            : JsonSerializer.Deserialize<List<string>>(q.OptionsEnJson) ?? new List<string>(),
                        IsCritical = q.QuestionOrder == 10 // Question 10 is the critical suicide ideation question
                    })
                    .ToList()
            };

            return dto;
        }

        public async Task<SurveyResultDto> ProcessSubmissionAsync(SubmitSurveyRequestDto request, string language)
        {
            _logger.LogInformation(
                "Processing survey submission for Mother {MotherProfileId}",
                request.MotherProfileId
            );

            // Normalize language
            language = NormalizeLanguage(language);

            // STEP 1: FREQUENCY VALIDATION            // Check 7-day rule using server CreatedAt timestamp
            await ValidateFrequencyRuleAsync(request.MotherProfileId, language);
            
            _logger.LogInformation(
                "Frequency validation passed for Mother {MotherProfileId}",
                request.MotherProfileId
            );

            // STEP 2: REQUEST VALIDATION
            var survey = await ValidateRequestAsync(request);

            // STEP 3: SCORE CALCULATION (with survey            // Calculate score and detect emergency flag
            var (totalScore, hasEmergencyFlag) = CalculateScore(request.Answers, survey.SurveyQuestions.ToList());

            if (hasEmergencyFlag)
            {
                _logger.LogWarning(
                    "EMERGENCY FLAG detected for Mother {MotherProfileId}. Critical question answered positively.",
                    request.MotherProfileId
                );
            }

            // STEP 4: RISK LEVEL DETERMINATION
            var riskLevel = DetermineRiskLevel(totalScore);

            // STEP 5: COLOR CODE ASSIGNMENT
            var colorCode = GetColorCode(riskLevel, hasEmergencyFlag);

            // STEP 6: LOCALIZED MESSAGING
            var message = GetMessage(riskLevel, language);
            var advice = GetAdvice(riskLevel, language);
            var emergencyMessage = hasEmergencyFlag ? SurveyMessages.GetEmergencyMessage(language) : null;

            // STEP 7: SAVE TO DATABASE
            var savedResponse = await SaveResponseAsync(request, totalScore, riskLevel, hasEmergencyFlag);

            // STEP 8: BUILD RESPONSE
            var result = new SurveyResultDto
            {
                ResponseId = savedResponse.Id,
                TotalScore = totalScore,
                RiskLevel = riskLevel,
                ColorCode = colorCode,
                Message = message,
                Advice = advice,
                HasEmergencyFlag = hasEmergencyFlag,
                EmergencyMessage = emergencyMessage,
                TakenDate = savedResponse.TakenDate,
                CreatedAt = savedResponse.CreatedAt,
                NextSurveyDate = savedResponse.CreatedAt.AddDays(7)
            };

            return result;
        }

        public async Task<List<SurveyResultDto>> GetSurveyHistoryAsync(Guid motherProfileId, string language, int pageNumber = 1, int pageSize = 10)
        {
            // Normalize language
            language = NormalizeLanguage(language);

            // Get history ordered by TakenDate with paging
            var responses = await _surveyRepository.GetMotherSurveyHistoryAsync(motherProfileId, pageNumber, pageSize);

            // Map to DTOs
            var results = responses.Select(r => new SurveyResultDto
            {
                ResponseId = r.Id,
                TotalScore = r.TotalScore,
                RiskLevel = r.RiskLevel,
                ColorCode = GetColorCode(r.RiskLevel, r.HasSuicidalIdeation),
                Message = GetMessage(r.RiskLevel, language),
                Advice = GetAdvice(r.RiskLevel, language),
                HasEmergencyFlag = r.HasSuicidalIdeation,
                EmergencyMessage = r.HasSuicidalIdeation ? SurveyMessages.GetEmergencyMessage(language) : null,
                TakenDate = r.TakenDate,
                CreatedAt = r.CreatedAt,
                NextSurveyDate = r.CreatedAt.AddDays(7)
            }).ToList();

            return results;
        }

        public async Task<(bool CanSubmit, DateTime? NextAllowedDate)> CanSubmitSurveyAsync(Guid motherProfileId)
        {
            var lastResponse = await _surveyRepository.GetMostRecentResponseAsync(motherProfileId);
            
            if (lastResponse == null)
            {
                return (true, null);
            }

            var currentTime = DateTime.UtcNow;
            var daysSinceLastSubmission = (currentTime - lastResponse.CreatedAt).TotalDays;

            if (daysSinceLastSubmission < 7)
            {
                var nextAllowedDate = lastResponse.CreatedAt.AddDays(7);
                return (false, nextAllowedDate);
            }

            return (true, null);
        }

        #region Private Helper Methods

        /// <summary>
        /// CRITICAL SECURITY METHOD: Validates 7-day frequency rule using SERVER CreatedAt timestamp
        /// </summary>
        private async Task ValidateFrequencyRuleAsync(Guid motherProfileId, string language)
        {
            var currentTime = DateTime.UtcNow;
            var lastResponse = await _surveyRepository.GetMostRecentResponseAsync(motherProfileId);

            if (lastResponse != null)
            {
                // CRITICAL: Use CreatedAt (server timestamp), NOT TakenDate (client-provided)
                var daysSinceLastSubmission = (currentTime - lastResponse.CreatedAt).TotalDays;

                if (daysSinceLastSubmission < 7)
                {
                    var nextAllowedDate = lastResponse.CreatedAt.AddDays(7);
                    var daysRemaining = (int)Math.Ceiling(7 - daysSinceLastSubmission);
                    var hoursRemaining = (7 * 24) - (currentTime - lastResponse.CreatedAt).TotalHours;

                    var validationError = new ValidationErrorDto
                    {
                        ErrorCode = "SUBMISSION_TOO_SOON",
                        Message = SurveyMessages.GetFrequencyErrorMessage(
                            language,
                            lastResponse.CreatedAt,
                            nextAllowedDate,
                            daysRemaining,
                            hoursRemaining),
                        LastSubmissionCreatedAt = lastResponse.CreatedAt,
                        NextAllowedDate = nextAllowedDate,
                        DaysRemaining = daysRemaining,
                        HoursRemaining = hoursRemaining
                    };

                    _logger.LogWarning(
                        "Survey submission frequency validation failed for Mother {MotherProfileId}. Days since last submission: {Days}. Next allowed: {NextAllowedDate}",
                        motherProfileId,
                        daysSinceLastSubmission,
                        nextAllowedDate
                    );

                    throw new SurveyValidationException(validationError);
                }
            }
        }

        /// <summary>
        /// Validates business logic: survey exists and question IDs are valid
        /// Basic validation (count, range, not null) is handled by FluentValidation
        /// </summary>
        private async Task<SurveyDefinition> ValidateRequestAsync(SubmitSurveyRequestDto request)
        {
            // Validate survey exists (using AsNoTracking from repository)
            var survey = await _surveyRepository.GetActiveSurveyWithQuestionsAsync();
            if (survey == null || survey.Id != request.SurveyDefinitionId)
            {
                _logger.LogWarning(
                    "Survey definition not found or mismatch for SurveyDefinitionId {RequestedSurveyId}",
                    request.SurveyDefinitionId
                );
                throw new NotFoundException("Active EPDS survey definition");
            }

            // Validate all question IDs belong to this survey
            var questionIds = survey.SurveyQuestions.Select(q => q.Id).ToHashSet();
            foreach (var answer in request.Answers)
            {
                if (!questionIds.Contains(answer.QuestionId))
                {
                    _logger.LogWarning(
                        "Invalid question ID {InvalidQuestionId} submitted for SurveyDefinitionId {SurveyId}",
                        answer.QuestionId,
                        request.SurveyDefinitionId
                    );
                    throw new ArgumentException($"Invalid question ID: {answer.QuestionId}");
                }
            }
            
            return survey; // Return survey for use in scoring
        }


        private (int TotalScore, bool HasEmergencyFlag) CalculateScore(List<AnswerDto> answers, List<SurveyQuestion> questions)
        {
            int totalScore = 0;
            bool hasEmergencyFlag = false;

            // Identify the critical question using the IsCritical domain property
            var criticalQuestion = questions.FirstOrDefault(q => q.IsCritical);

            if (criticalQuestion == null)
            {
                _logger.LogError("Critical Question definition is missing in the active survey. This is an unexpected configuration error.");
                throw new InvalidOperationException("Critical Question definition is missing.");
            }

            foreach (var answer in answers)
            {
                // 1. Accumulate total score (SelectedIndex 0-3 represents the points)
                totalScore += answer.SelectedIndex;

                // 2. Check for emergency flag if the answer corresponds to the critical question ID
                if (answer.QuestionId == criticalQuestion.Id && answer.SelectedIndex > 0)
                {
                    hasEmergencyFlag = true;
                }
            }

            return (totalScore, hasEmergencyFlag);
        }

        private RiskLevel DetermineRiskLevel(int totalScore)
        {
            if (totalScore <= 8)
            {
                return RiskLevel.Low;
            }
            else if (totalScore >= 9 && totalScore <= 12)
            {
                return RiskLevel.Moderate;
            }
            else // totalScore >= 13
            {
                return RiskLevel.High;
            }
        }

        private string GetColorCode(RiskLevel riskLevel, bool hasEmergencyFlag)
        {
            // Emergency flag overrides everything to Red
            if (hasEmergencyFlag)
            {
                return "Red";
            }

            return riskLevel switch
            {
                RiskLevel.Low => "Green",
                RiskLevel.Moderate => "Orange",
                RiskLevel.High => "Red",
                _ => "Green"
            };
        }

        private string GetMessage(RiskLevel riskLevel, string language)
        {
            return riskLevel switch
            {
                RiskLevel.Low => SurveyMessages.GetLowRiskMessage(language),
                RiskLevel.Moderate => SurveyMessages.GetModerateRiskMessage(language),
                RiskLevel.High => SurveyMessages.GetHighRiskMessage(language),
                _ => SurveyMessages.GetLowRiskMessage(language)
            };
        }

        private string GetAdvice(RiskLevel riskLevel, string language)
        {
            return riskLevel switch
            {
                RiskLevel.Low => SurveyMessages.GetLowRiskAdvice(language),
                RiskLevel.Moderate => SurveyMessages.GetModerateRiskAdvice(language),
                RiskLevel.High => SurveyMessages.GetHighRiskAdvice(language),
                _ => SurveyMessages.GetLowRiskAdvice(language)
            };
        }

        private async Task<SurveyResponse> SaveResponseAsync(
            SubmitSurveyRequestDto request,
            int totalScore,
            RiskLevel riskLevel,
            bool hasEmergencyFlag)
        {
            // Serialize answers to JSON
            var selectedAnswersJson = JsonSerializer.Serialize(request.Answers);

            // Create entity
            var response = new SurveyResponse
            {
                SurveyDefinitionId = request.SurveyDefinitionId,
                MotherProfileId = request.MotherProfileId,
                TotalScore = totalScore,
                RiskLevel = riskLevel,
                TakenDate = request.TakenDate, // CLIENT-PROVIDED 
                // CreatedAt will be set automatically by BaseEntity (SERVER timestamp)
                SelectedAnswersJson = selectedAnswersJson,
                HasSuicidalIdeation = hasEmergencyFlag
            };

            // Persist to database
            var savedResponse = await _surveyRepository.CreateResponseAsync(response);

            _logger.LogInformation(
                "Survey processed successfully. Mother: {MotherProfileId}, Score: {Score}, Risk: {RiskLevel}, Emergency: {HasEmergency}",
                request.MotherProfileId,
                totalScore,
                riskLevel,
                hasEmergencyFlag
            );
            return savedResponse;
        }

        private string NormalizeLanguage(string language)
        {
            if (string.IsNullOrWhiteSpace(language))
            {
                return "en";
            }

            language = language.ToLower().Trim();
            return language == "ar" ? "ar" : "en";
        }

        #endregion
    }
}
