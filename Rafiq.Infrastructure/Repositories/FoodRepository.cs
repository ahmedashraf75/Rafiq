using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Enums;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Repositories
{
    public class FoodRepository : IFoodRepository
    {
        private readonly ApplicationDbContext _context;

        public FoodRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Food>> GetAllFoodsAsync()
        {
            return await _context.Foods.OrderBy(f => f.Category).ThenBy(f => f.Name).ToListAsync();
        }

        public async Task<IEnumerable<Food>> GetFoodsByCategoryAsync(FoodCategory category)
        {
            return await _context.Foods
                .Where(f => f.Category == category)
                .OrderBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Food>> GetFoodsByTrimesterAsync(Trimester trimester)
        {
            return await _context.Foods
                .Where(f => f.RecommendedTrimester == null || f.RecommendedTrimester == trimester)
                .OrderBy(f => f.Category)
                .ThenBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<string>> GetAllCategoriesAsync()
        {
            // Return all 4 category names from the enum — always consistent
            return await Task.FromResult(Enum.GetNames(typeof(FoodCategory)));
        }

        public async Task<Food> GetFoodByIdAsync(Guid id)
        {
            return await _context.Foods.FindAsync(id);
        }

        public async Task AddFoodAsync(Food food)
        {
            await _context.Foods.AddAsync(food);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteFoodAsync(Guid id)
        {
            var food = await _context.Foods.FindAsync(id);
            if (food == null)
            {
                return false;
            }

            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
