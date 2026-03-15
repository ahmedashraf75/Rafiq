using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/delivery-prediction")]
    [Authorize]
    public class DeliveryPredictionController : ControllerBase
    {
        private readonly IDeliveryPredictionService _deliveryPredictionService;

        public DeliveryPredictionController(IDeliveryPredictionService deliveryPredictionService)
        {
            _deliveryPredictionService = deliveryPredictionService;
        }

        [HttpPost("predict")]
        public async Task<IActionResult> Predict([FromBody] DeliveryPredictionRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var prediction = await _deliveryPredictionService.PredictAsync(request.Features, cancellationToken);

                // Return the model prediction directly as requested ("csection" or "normal").
                return Ok(prediction);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    status = "Error",
                    message = "Failed to call external delivery prediction service.",
                    detail = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    status = "Error",
                    message = ex.Message
                });
            }
        }
    }
}
