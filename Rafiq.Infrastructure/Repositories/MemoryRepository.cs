using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.General;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Repositories
{
    public class MemoryRepository : IMemoryRepository
    {
        private readonly ApplicationDbContext _context;

        public MemoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Memory?> GetByIdAsync(Guid id)
        {
            return await _context.Memories
                .Include(m => m.MotherProfile)
                .ThenInclude(mp => mp.User)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<Memory>> GetAllByMotherIdAsync(Guid motherId)
        {
            return await _context.Memories
                .Include(m => m.MotherProfile)
                .ThenInclude(mp => mp.User)
                .Where(m => m.MotherProfileId == motherId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task AddAsync(Memory memory)
        {
            await _context.Memories.AddAsync(memory);
        }

        public async Task RemoveAsync(Memory memory)
        {
            _context.Memories.Remove(memory);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
