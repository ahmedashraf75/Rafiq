using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Foods;
using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.Foods
{
    public class FoodService : IFoodService
    {
        private readonly IFoodRepository _foodRepository;

        public FoodService(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;
        }

        public async Task<IEnumerable<FoodDto>> GetAllFoodsAsync()
        {
            var foods = await _foodRepository.GetAllFoodsAsync();
            return foods.Select(f => MapToDto(f));
        }

        public async Task<IEnumerable<FoodDto>> GetFoodsByCategoryAsync(FoodCategory category)
        {
            var foods = await _foodRepository.GetFoodsByCategoryAsync(category);
            return foods.Select(f => MapToDto(f));
        }

        public async Task<FoodDto> GetFoodByIdAsync(Guid id)
        {
            var food = await _foodRepository.GetFoodByIdAsync(id);
            if (food == null) return null;
            return MapToDto(food);
        }

        public async Task<FoodDto> CreateFoodAsync(FoodDto foodDto)
        {
            var food = new Food
            {
                Name = foodDto.Name,
                Description = foodDto.Description,
                ImageUrl = foodDto.ImageUrl,
                Category = foodDto.Category
            };

            await _foodRepository.AddFoodAsync(food);
            
            foodDto.Id = food.Id;
            return foodDto;
        }

        public async Task<bool> DeleteFoodAsync(Guid id)
        {
            return await _foodRepository.DeleteFoodAsync(id);
        }

        private FoodDto MapToDto(Food food)
        {
            return new FoodDto
            {
                Id = food.Id,
                Name = food.Name,
                Description = food.Description,
                ImageUrl = food.ImageUrl,
                Category = food.Category
            };
        }
    }
}
