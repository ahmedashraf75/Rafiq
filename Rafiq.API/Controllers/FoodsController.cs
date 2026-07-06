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

        /// <summary>
        /// Get all food items.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllFoods()
        {
            var foods = await _foodService.GetAllFoodsAsync();
            return Ok(new { status = "Success", message = "Foods retrieved successfully.", data = foods });
        }

        /// <summary>
        /// Get all available food categories (Vegetables, Proteins, Fruits, Dairy).
        /// </summary>
        [HttpGet("categories")]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _foodService.GetAllCategoriesAsync();
            return Ok(new { status = "Success", data = categories });
        }

        /// <summary>
        /// Get foods by category name (e.g. "Vegetables", "Proteins", "Fruits", "Dairy").
        /// </summary>
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetFoodsByCategory(string category)
        {
            if (Enum.TryParse<FoodCategory>(category, true, out var foodCategory))
            {
                var foods = await _foodService.GetFoodsByCategoryAsync(foodCategory);
                return Ok(new
                {
                    status = "Success",
                    message = $"Foods in category '{category}' retrieved successfully.",
                    data = foods
                });
            }

            return BadRequest(new { status = "Error", message = $"Invalid food category '{category}'. Valid values: Vegetables, Proteins, Fruits, Dairy." });
        }

        /// <summary>
        /// Get foods recommended for a specific pregnancy trimester (1, 2, or 3).
        /// Foods with no trimester restriction are included in all trimesters.
        /// </summary>
        [HttpGet("trimester/{trimester:int}")]
        public async Task<IActionResult> GetFoodsByTrimester(int trimester)
        {
            if (trimester < 1 || trimester > 3)
            {
                return BadRequest(new
                {
                    status = "Error",
                    message = "Invalid trimester. Must be 1 (First), 2 (Second), or 3 (Third)."
                });
            }

            var foods = await _foodService.GetFoodsByTrimesterAsync(trimester);
            return Ok(new { status = "Success", data = foods });
        }

        /// <summary>
        /// Admin-only: Create a new food item.
        /// </summary>
        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpPost]
        public async Task<IActionResult> CreateFood([FromBody] CreateFoodDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdFood = await _foodService.CreateFoodAsync(dto);
            return CreatedAtAction(nameof(GetAllFoods), new { id = createdFood.Id },
                new { status = "Success", message = "Food created successfully.", data = createdFood });
        }

        /// <summary>
        /// Admin-only: Delete a food item by ID.
        /// </summary>
        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpDelete("{id:guid}")]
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
