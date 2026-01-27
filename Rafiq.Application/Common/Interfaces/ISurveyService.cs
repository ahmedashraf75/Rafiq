using Rafiq.Application.DTOs.Survey;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    /// <summary>
    /// Service interface for EPDS Survey operations
    /// </summary>
    public interface ISurveyService
    {
        /// <summary>
        /// Retrieves the EPDS survey with localized questions and options.
        /// </summary>
        /// <param name="language">Language code: "en" or "ar"</param>
        /// <returns>Localized survey definition with all questions</returns>
        Task<SurveyDefinitionDto> GetLocalizedSurveyAsync(string language);

        /// <summary>
        /// Processes survey submission, calculates score, determines risk level,
        /// and returns localized result with appropriate messaging.
        /// Validates 7-day frequency rule using SERVER CreatedAt timestamps.
        /// </summary>
        /// <param name="request">Survey answers from the user</param>
        /// <param name="language">Language code for response messages</param>
        /// <returns>Calculated results with risk assessment and guidance</returns>
        /// <exception cref="InvalidOperationException">Thrown when frequency rule violated</exception>
        Task<SurveyResultDto> ProcessSubmissionAsync(SubmitSurveyRequestDto request, string language);

        /// <summary>
        /// Retrieves a user's survey history with results.
        /// Supports paging for better performance with large datasets.
        /// </summary>
        /// <param name="motherProfileId">Mother's profile ID</param>
        /// <param name="language">Language code for localized content</param>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10)</param>
        /// <returns>List of previous survey results ordered by TakenDate</returns>
        Task<List<SurveyResultDto>> GetSurveyHistoryAsync(Guid motherProfileId, string language, int pageNumber = 1, int pageSize = 10);
        
        /// <summary>
        /// Checks if a mother can submit a new survey based on 7-day rule.
        /// Uses SERVER CreatedAt timestamp for validation.
        /// </summary>
        /// <param name="motherProfileId">Mother's profile ID</param>
        /// <returns>Can submit and next allowed date if blocked</returns>
        Task<(bool CanSubmit, DateTime? NextAllowedDate)> CanSubmitSurveyAsync(Guid motherProfileId);
    }
}
