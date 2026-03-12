using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Repositories
{
    public class GrowthRecordRepository : IGrowthRecordRepository
    {
        private readonly ApplicationDbContext _context;

        public GrowthRecordRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(GrowthRecord growthRecord)
        {
            await _context.GrowthRecords.AddAsync(growthRecord);
        }

        public async Task<List<GrowthRecord>> GetByChildIdAsync(Guid childId)
        {
            return await _context.GrowthRecords
                .Where(g => g.ChildID == childId && !g.IsDeleted)
                .OrderBy(g => g.DateMeasured)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
