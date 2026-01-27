using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Exceptions;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Survey;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    /// <summary>
    /// API Controller for EPDS Survey operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SurveysController : ControllerBase
    {
        private readonly ISurveyService _surveyService;

        public SurveysController(ISurveyService surveyService)
        {
            _surveyService = surveyService;
        }

        /// <summary>
        /// Get the EPDS survey with localized content
        /// </summary>
        /// <param name="lang">Language code: "en" or "ar"</param>
        /// <returns>Localized survey definition</returns>
        [HttpGet("epds")]
        [ProducesResponseType(typeof(SurveyDefinitionDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetEpdsSurvey([FromQuery] string? lang = null)
        {
            var language = GetLanguageFromRequest(lang);
            var survey = await _surveyService.GetLocalizedSurveyAsync(language);
            return Ok(survey);
        }

        /// <summary>
        /// Submit EPDS survey responses and get results
        /// </summary>
        /// <param name="request">Survey submission data</param>
        /// <param name="lang">Language code for response messages</param>
        /// <returns>Survey results with risk assessment</returns>
        [HttpPost("epds/submit")]
        [ProducesResponseType(typeof(SurveyResultDto), 200)]
        [ProducesResponseType(typeof(ValidationErrorDto), 400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> SubmitEpdsSurvey(
            [FromBody] SubmitSurveyRequestDto request,
            [FromQuery] string? lang = null)
        {
            var language = GetLanguageFromRequest(lang);
            var result = await _surveyService.ProcessSubmissionAsync(request, language);
            return Ok(result);
        }

        /// <summary>
        /// Get survey history for a mother with paging support
        /// </summary>
        /// <param name="motherProfileId">Mother's profile ID</param>
        /// <param name="lang">Language code for localized content</param>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10)</param>
        /// <returns>List of previous survey results</returns>
        [HttpGet("history/{motherProfileId}")]
        [ProducesResponseType(typeof(List<SurveyResultDto>), 200)]
        public async Task<IActionResult> GetSurveyHistory(
            Guid motherProfileId,
            [FromQuery] string? lang = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var language = GetLanguageFromRequest(lang);
            var history = await _surveyService.GetSurveyHistoryAsync(motherProfileId, language, pageNumber, pageSize);
            return Ok(history);
        }

        /// <summary>
        /// Check if a mother can submit a survey (7-day rule)
        /// </summary>
        /// <param name="motherProfileId">Mother's profile ID</param>
        /// <returns>Can submit status and next allowed date</returns>
        [HttpGet("can-submit/{motherProfileId}")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> CanSubmitSurvey(Guid motherProfileId)
        {
            var (canSubmit, nextAllowedDate) = await _surveyService.CanSubmitSurveyAsync(motherProfileId);
            
            return Ok(new
            {
                canSubmit = canSubmit,
                nextAllowedDate = nextAllowedDate?.ToString("yyyy-MM-ddTHH:mm:ssZ")
            });
        }

        #region Private Helpers

        /// <summary>
        /// Gets language from query parameter or Accept-Language header
        /// </summary>
        private string GetLanguageFromRequest(string? queryLang)
        {
            // Priority 1: Query parameter
            if (!string.IsNullOrWhiteSpace(queryLang))
            {
                return queryLang.ToLower().Trim();
            }

            // Priority 2: Accept-Language header
            var acceptLanguage = Request.Headers["Accept-Language"].ToString();
            if (!string.IsNullOrWhiteSpace(acceptLanguage))
            {
                // Extract first language code (e.g., "ar-EG,ar;q=0.9" -> "ar")
                var firstLang = acceptLanguage.Split(',')[0].Split('-')[0].Trim().ToLower();
                return firstLang;
            }

            // Default: English
            return "en";
        }

        #endregion
    }
}
