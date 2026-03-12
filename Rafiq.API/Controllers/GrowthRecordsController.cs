using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class GrowthRecordsController : ControllerBase
    {
        private readonly IGrowthTrackingService _growthTrackingService;

        public GrowthRecordsController(IGrowthTrackingService growthTrackingService)
        {
            _growthTrackingService = growthTrackingService;
        }

        [HttpPost]
        public async Task<IActionResult> AddGrowthRecord([FromBody] CreateGrowthRecordDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdRecord = await _growthTrackingService.AddGrowthRecordAsync(dto);
                return Ok(new { status = "Success", message = "Growth record added successfully.", data = createdRecord });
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
        public async Task<IActionResult> GetChildGrowthDashboard(Guid childId)
        {
            var dashboard = await _growthTrackingService.GetGrowthDashboardAsync(childId);
            if (dashboard == null)
            {
                return NotFound(new { status = "Error", message = "Child not found." });
            }

            return Ok(new { status = "Success", data = dashboard });
        }
    }
}
