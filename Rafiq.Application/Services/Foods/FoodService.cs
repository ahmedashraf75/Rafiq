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
            return foods.Select(MapToDto);
        }

        public async Task<IEnumerable<FoodDto>> GetFoodsByCategoryAsync(FoodCategory category)
        {
            var foods = await _foodRepository.GetFoodsByCategoryAsync(category);
            return foods.Select(MapToDto);
        }

        public async Task<IEnumerable<FoodDto>> GetFoodsByTrimesterAsync(int trimester)
        {
            if (!Enum.IsDefined(typeof(Trimester), trimester))
            {
                return Enumerable.Empty<FoodDto>();
            }

            var trimesterEnum = (Trimester)trimester;
            var foods = await _foodRepository.GetFoodsByTrimesterAsync(trimesterEnum);
            return foods.Select(MapToDto);
        }

        public async Task<IEnumerable<string>> GetAllCategoriesAsync()
        {
            return await _foodRepository.GetAllCategoriesAsync();
        }

        public async Task<FoodDto> GetFoodByIdAsync(Guid id)
        {
            var food = await _foodRepository.GetFoodByIdAsync(id);
            if (food == null) return null!;
            return MapToDto(food);
        }

        public async Task<FoodDto> CreateFoodAsync(CreateFoodDto dto)
        {
            var food = new Food
            {
                Name = dto.Name,
                NameAr = dto.NameAr,
                Description = dto.Description,
                DescriptionAr = dto.DescriptionAr,
                Benefits = dto.Benefits,
                BenefitsAr = dto.BenefitsAr,
                ImageUrl = dto.ImageUrl,
                Category = dto.Category,
                RecommendedTrimester = dto.RecommendedTrimester
            };

            await _foodRepository.AddFoodAsync(food);
            return MapToDto(food);
        }

        public async Task<bool> DeleteFoodAsync(Guid id)
        {
            return await _foodRepository.DeleteFoodAsync(id);
        }

        private static FoodDto MapToDto(Food food)
        {
            return new FoodDto
            {
                Id = food.Id,
                Name = food.Name,
                NameAr = food.NameAr,
                Description = food.Description,
                DescriptionAr = food.DescriptionAr,
                Benefits = food.Benefits,
                BenefitsAr = food.BenefitsAr,
                ImageUrl = food.ImageUrl,
                Category = food.Category,
                RecommendedTrimester = food.RecommendedTrimester
            };
        }
    }
}
