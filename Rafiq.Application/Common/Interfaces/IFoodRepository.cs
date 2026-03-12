using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IFoodRepository
    {
        Task<IEnumerable<Food>> GetAllFoodsAsync();
        Task<IEnumerable<Food>> GetFoodsByCategoryAsync(FoodCategory category);
        Task<Food> GetFoodByIdAsync(System.Guid id);
        Task AddFoodAsync(Food food);
    }
}
