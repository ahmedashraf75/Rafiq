using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Medical;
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
    }
}
