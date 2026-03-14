using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PostpartumSurveysController : ControllerBase
    {
        private readonly IPostpartumSurveyService _surveyService;
        private readonly IMotherProfileRepository _motherProfileRepo;
        private readonly ApplicationDbContext _context;

        public PostpartumSurveysController(
            IPostpartumSurveyService surveyService,
            IMotherProfileRepository motherProfileRepo,
            ApplicationDbContext context)
        {
            _surveyService = surveyService;
            _motherProfileRepo = motherProfileRepo;
            _context = context;
        }

        /// <summary>
        /// Resolves the MotherProfile.Id for the currently logged-in user from the JWT token.
        /// Returns Guid.Empty if the token is invalid or the profile does not exist.
        /// </summary>
        private async Task<Guid> GetMotherIdAsync()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdString, out Guid parsedUserId))
            {
                var profile = await _motherProfileRepo.GetByUserIdAsync(parsedUserId);
                if (profile != null) return profile.Id;
            }
            return Guid.Empty;
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitSurvey([FromBody] SubmitSurveyDto dto)
        {
            // FluentValidation automatically rejects invalid arrays before this runs.

            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty)
                return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });

            var surveyRecord = await _surveyService.ProcessSurveyAsync(dto.Answers, motherId);
            _context.PostpartumSurveys.Add(surveyRecord);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                status = "Success",
                totalScore = surveyRecord.TotalScore,
                riskLevel = surveyRecord.RiskLevel,
                message = "Survey saved successfully."
            });
        }
    }
}
