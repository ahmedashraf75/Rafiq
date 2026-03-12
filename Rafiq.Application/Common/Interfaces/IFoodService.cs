using Rafiq.Application.DTOs.Foods;
using Rafiq.Domain.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IFoodService
    {
        Task<IEnumerable<FoodDto>> GetAllFoodsAsync();
        Task<IEnumerable<FoodDto>> GetFoodsByCategoryAsync(FoodCategory category);
        Task<FoodDto> GetFoodByIdAsync(System.Guid id);
        Task<FoodDto> CreateFoodAsync(FoodDto foodDto);
    }
}
