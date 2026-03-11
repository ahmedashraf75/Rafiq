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
    public class VaccinationRepository : IVaccinationRepository
    {
        private readonly ApplicationDbContext _context;

        public VaccinationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Vaccination?> GetByIdAsync(Guid id)
        {
            return await _context.Vaccinations.FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<List<Vaccination>> GetAllByChildIdAsync(Guid childId)
        {
            return await _context.Vaccinations
                .Where(v => v.ChildID == childId)
                .OrderBy(v => v.DueDate)
                .ToListAsync();
        }

        public async Task AddAsync(Vaccination vaccination)
        {
            await _context.Vaccinations.AddAsync(vaccination);
        }

        public async Task UpdateAsync(Vaccination vaccination)
        {
            _context.Vaccinations.Update(vaccination);
            await Task.CompletedTask;
        }

        public async Task RemoveAsync(Vaccination vaccination)
        {
            _context.Vaccinations.Remove(vaccination);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
