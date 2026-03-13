using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical;
using System;
using System.Collections.Generic;
using System.Linq;
using Rafiq.Infrastructure.Persistence;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Repositories
{
    public class ChildRepository : IChildRepository
    {
        private readonly ApplicationDbContext _context;

        public ChildRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Child child)
        {
            await _context.Children.AddAsync(child);
            await _context.SaveChangesAsync();
        }

        public async Task<Child?> GetByIdAsync(Guid childId)
        {
            return await _context.Children
                .FirstOrDefaultAsync(c => c.Id == childId && !c.IsDeleted);
        }

        public async Task<List<Child>> GetByMotherIdAsync(Guid motherProfileId)
        {
            return await _context.Children
                .Where(c => c.MotherProfileId == motherProfileId && !c.IsDeleted)
                .OrderBy(c => c.DateOfBirth)
                .ToListAsync();
        }
    }
}
