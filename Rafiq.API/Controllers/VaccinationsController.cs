using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Medical;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VaccinationsController : ControllerBase
    {
        private readonly IVaccinationService _vaccinationService;

        public VaccinationsController(IVaccinationService vaccinationService)
        {
            _vaccinationService = vaccinationService;
        }

        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpPost("CreateVaccine")]
        public async Task<IActionResult> CreateVaccination([FromBody] CreateVaccinationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var newVaccination = await _vaccinationService.CreateVaccinationAsync(dto);
                return Ok(new { status = "Success", message = "Vaccination record created.", data = newVaccination });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { status = "Error", message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { status = "Error", message = ex.Message });
            }
        }

        [HttpGet("child/{childId}")]
        public async Task<IActionResult> GetAllVaccinationsScheduled(Guid childId)
        {
            var vaccinations = await _vaccinationService.GetAllVaccinationsByChildIdAsync(childId);
            return Ok(new { status = "Success", data = vaccinations });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetVaccinationById(Guid id)
        {
            var vaccination = await _vaccinationService.GetVaccinationByIdAsync(id);
            if (vaccination == null) return NotFound(new { status = "Error", message = "Vaccination not found." });

            return Ok(new { status = "Success", data = vaccination });
        }

        [HttpPatch("{id}/schedule")]
        public async Task<IActionResult> ScheduleVaccination(Guid id, [FromBody] ScheduleVaccinationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            VaccinationResponseDto? updatedVaccination;
            try
            {
                updatedVaccination = await _vaccinationService.ScheduleVaccinationAsync(id, dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { status = "Error", message = ex.Message });
            }

            if (updatedVaccination == null) return NotFound(new { status = "Error", message = "Vaccination not found." });

            return Ok(new { status = "Success", message = "Vaccination scheduled.", data = updatedVaccination });
        }

        [HttpPatch("{id}/mark-taken")]
        public async Task<IActionResult> MarkVaccinationAsTaken(Guid id, [FromQuery] DateTime takenDate)
        {
            if (takenDate == default)
            {
                takenDate = DateTime.UtcNow;
            }

            var updatedVaccination = await _vaccinationService.MarkAsTakenAsync(id, takenDate);
            if (updatedVaccination == null) return NotFound(new { status = "Error", message = "Vaccination not found." });

            return Ok(new { status = "Success", message = "Vaccination marked as taken.", data = updatedVaccination });
        }

        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVaccination(Guid id)
        {
            await _vaccinationService.DeleteVaccinationAsync(id);
            return Ok(new { status = "Success", message = "Vaccination deleted." });
        }
    }
}
