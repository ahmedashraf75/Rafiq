using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Foods;
using Rafiq.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FoodsController : ControllerBase
    {
        private readonly IFoodService _foodService;

        public FoodsController(IFoodService foodService)
        {
            _foodService = foodService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFoods()
        {
            var foods = await _foodService.GetAllFoodsAsync();
            return Ok(new { status = "Success", message = "Foods retrieved successfully.", data = foods });
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetFoodsByCategory(string category)
        {
            if (Enum.TryParse<FoodCategory>(category, true, out var foodCategory))
            {
                var foods = await _foodService.GetFoodsByCategoryAsync(foodCategory);
                return Ok(new { status = "Success", message = $"Foods in category {category} retrieved successfully.", data = foods });
            }
            return BadRequest(new { status = "Error", message = "Invalid food category." });
        }

        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpPost]
        public async Task<IActionResult> CreateFood([FromBody] FoodDto foodDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdFood = await _foodService.CreateFoodAsync(foodDto);
            return CreatedAtAction(nameof(GetAllFoods), new { id = createdFood.Id }, new { status = "Success", message = "Food created successfully.", data = createdFood });
        }

        /// <summary>
        /// Admin-only: Delete a food item by ID.
        /// </summary>
        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(Guid id)
        {
            var deleted = await _foodService.DeleteFoodAsync(id);
            if (!deleted)
            {
                return NotFound(new { status = "Error", message = "Food not found." });
            }

            return Ok(new { status = "Success", message = "Food deleted successfully." });
        }
    }
}
