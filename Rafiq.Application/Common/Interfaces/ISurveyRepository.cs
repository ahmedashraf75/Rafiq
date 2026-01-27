using Rafiq.Domain.Entities.Medical.Surveys;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    /// <summary>
    /// Repository interface for Survey operations
    /// </summary>
    public interface ISurveyRepository
    {
        /// <summary>
        /// Gets the active EPDS survey definition with all questions
        /// </summary>
        Task<SurveyDefinition?> GetActiveSurveyWithQuestionsAsync();

        /// <summary>
        /// Gets the most recent survey response for a mother.
        /// CRITICAL: Used for frequency validation - must fetch CreatedAt timestamp
        /// </summary>
        /// <param name="motherProfileId">Mother's profile ID</param>
        /// <returns>Most recent response ordered by CreatedAt DESC</returns>
        Task<SurveyResponse?> GetMostRecentResponseAsync(Guid motherProfileId);

        /// <summary>
        /// Creates a new survey response with both TakenDate (client) and CreatedAt (server)
        /// </summary>
        Task<SurveyResponse> CreateResponseAsync(SurveyResponse response);

        /// <summary>
        /// Gets survey history for a mother ordered by TakenDate (clinical chronology)
        /// Supports paging for performance with large datasets
        /// </summary>
        Task<List<SurveyResponse>> GetMotherSurveyHistoryAsync(Guid motherProfileId, int pageNumber = 1, int pageSize = 10);
    }
}
