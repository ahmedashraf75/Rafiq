using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Users;
using Rafiq.Infrastructure.Persistence;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.Repositories
{
    public class MotherProfileRepository : IMotherProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public MotherProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(MotherProfile motherProfile)
        {
            await _context.MotherProfiles.AddAsync(motherProfile);
            await _context.SaveChangesAsync();
        }
    }
}
