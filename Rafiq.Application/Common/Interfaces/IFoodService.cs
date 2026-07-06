using Rafiq.Application.DTOs.Foods;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IFoodService
    {
        Task<IEnumerable<FoodDto>> GetAllFoodsAsync();
        Task<IEnumerable<FoodDto>> GetFoodsByCategoryAsync(FoodCategory category);
        Task<IEnumerable<FoodDto>> GetFoodsByTrimesterAsync(int trimester);
        Task<IEnumerable<string>> GetAllCategoriesAsync();
        Task<FoodDto> GetFoodByIdAsync(Guid id);
        Task<FoodDto> CreateFoodAsync(CreateFoodDto dto);
        Task<bool> DeleteFoodAsync(Guid id);
    }
}
