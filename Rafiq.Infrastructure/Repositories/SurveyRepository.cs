using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical.Surveys;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for Survey operations
    /// </summary>
    public class SurveyRepository : ISurveyRepository
    {
        private readonly ApplicationDbContext _context;

        public SurveyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SurveyDefinition?> GetActiveSurveyWithQuestionsAsync()
        {
            // AsNoTracking for read-only performance improvement
            return await _context.SurveyDefinitions
                .AsNoTracking()
                .Include(sd => sd.SurveyQuestions.OrderBy(q => q.QuestionOrder))
                .Where(sd => sd.IsActive && !sd.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<SurveyResponse?> GetMostRecentResponseAsync(Guid motherProfileId)
        {
            // CRITICAL: Order by CreatedAt (server timestamp) for frequency validation
            // AsNoTracking for read-only performance improvement
            return await _context.SurveyResponses
                .AsNoTracking()
                .Where(sr => sr.MotherProfileId == motherProfileId && !sr.IsDeleted)
                .OrderByDescending(sr => sr.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<SurveyResponse> CreateResponseAsync(SurveyResponse response)
        {
            _context.SurveyResponses.Add(response);
            await _context.SaveChangesAsync();
            return response;
        }

        public async Task<List<SurveyResponse>> GetMotherSurveyHistoryAsync(Guid motherProfileId, int pageNumber = 1, int pageSize = 10)
        {
            // Order by TakenDate (clinical chronology) for display purposes
            // AsNoTracking for read-only performance improvement
            // Paging for better performance with large datasets
            return await _context.SurveyResponses
                .AsNoTracking()
                .Where(sr => sr.MotherProfileId == motherProfileId && !sr.IsDeleted)
                .OrderByDescending(sr => sr.TakenDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
