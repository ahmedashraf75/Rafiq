using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IFoodRepository
    {
        Task<IEnumerable<Food>> GetAllFoodsAsync();
        Task<IEnumerable<Food>> GetFoodsByCategoryAsync(FoodCategory category);
        Task<IEnumerable<Food>> GetFoodsByTrimesterAsync(Trimester trimester);
        Task<IEnumerable<string>> GetAllCategoriesAsync();
        Task<Food> GetFoodByIdAsync(Guid id);
        Task AddFoodAsync(Food food);
        Task<bool> DeleteFoodAsync(Guid id);
    }
}
