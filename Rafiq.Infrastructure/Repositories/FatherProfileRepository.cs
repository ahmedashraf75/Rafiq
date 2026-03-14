using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Users;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Repositories
{
    public class FatherProfileRepository : IFatherProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public FatherProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<FatherProfile?> GetByUserIdAsync(Guid userId)
        {
            return await _context.Set<FatherProfile>().FirstOrDefaultAsync(f => f.UserId == userId);
        }

        public async Task UpdateAsync(FatherProfile fatherProfile)
        {
            _context.Set<FatherProfile>().Update(fatherProfile);
            await _context.SaveChangesAsync();
        }

        public async Task CreateAsync(FatherProfile fatherProfile)
        {
            await _context.Set<FatherProfile>().AddAsync(fatherProfile);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Returns the father profile linked to the given mother profile, but ONLY if
        /// the connection has been approved. Returns null if no approved link exists.
        /// </summary>
        public async Task<FatherProfile?> GetByLinkedMotherProfileIdAsync(Guid motherProfileId)
        {
            return await _context.Set<FatherProfile>()
                .Include(f => f.User)           // needed to access UserId for in-app notification
                .FirstOrDefaultAsync(f =>
                    f.LinkedMotherProfileId == motherProfileId &&
                    f.IsConnectionApproved);
        }
    }
}

