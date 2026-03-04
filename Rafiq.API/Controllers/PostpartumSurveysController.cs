using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs;
using Rafiq.Infrastructure.Persistence;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostpartumSurveysController : ControllerBase
    { 
        private readonly IPostpartumSurveyService _surveyService;
        private readonly ApplicationDbContext _context;
        public PostpartumSurveysController(IPostpartumSurveyService surveyService,ApplicationDbContext context)
        {
            _surveyService = surveyService;
            _context = context;
        }
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitSurvey([FromBody] SubmitSurveyDto dto)
        {
            // Note: FluentValidation automatically checks the DTO here. 
            // If the array does not have 10 numbers, or has bad numbers, 
            // the code stops automatically and returns a 400 Bad Request.

            // 1. Get the Mother ID (For now, we use a temporary fake ID)
            Guid motherId = Guid.Parse("2ea07a0e-d971-4b03-94c9-fe5d68f04cd9"); // Temporary 

            // 2. Send the clean array to the Service to do the math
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
