using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using Rafiq.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExercisesController : ControllerBase
    {
        private readonly IExerciseService _exerciseService;

        public ExercisesController(IExerciseService exerciseService)
        {
            _exerciseService = exerciseService;
        }

        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpPost]
        public async Task<IActionResult> CreateExercise([FromForm] CreateExerciseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newExercise = await _exerciseService.CreateExerciseAsync(dto);
            return Ok(new { status = "Success", message = "Exercise created.", data = newExercise });
        }

        [HttpGet]
        public async Task<IActionResult> GetExercises(Trimester trimester)
        {
            if (!Enum.IsDefined(typeof(Trimester), trimester))
            {
                return BadRequest(new { status = "Error", message = "Invalid Trimester value. Must be 1 (First), 2 (Second), or 3 (Third)." });
            }

            var exercises = await _exerciseService.GetAllExercisesByTrimesterAsync(trimester);
            return Ok(new { status = "Success", data = exercises });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExerciseById(Guid id)
        {
            var exercise = await _exerciseService.GetExerciseByIdAsync(id);
            if (exercise == null) return NotFound(new { status = "Error", message = "Exercise not found." });

            return Ok(new { status = "Success", data = exercise });
        }

        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExercise(Guid id)
        {
            await _exerciseService.DeleteExerciseAsync(id);
            return Ok(new { status = "Success", message = "Exercise deleted." });
        }
    }
}
