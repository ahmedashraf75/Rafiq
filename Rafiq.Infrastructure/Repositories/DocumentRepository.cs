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
    public class DocumentRepository : IDocumentRepository
    {
        private readonly ApplicationDbContext _context;

        public DocumentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Document?> GetByIdAsync(Guid id)
        {
            return await _context.Documents
                .Include(d => d.MotherProfile)
                .ThenInclude(mp => mp.User)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<Document>> GetAllByMotherIdAsync(Guid motherId)
        {
            return await _context.Documents
                .Include(d => d.MotherProfile)
                .ThenInclude(mp => mp.User)
                .Where(d => d.MotherProfileId == motherId)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
        }

        public async Task AddAsync(Document document)
        {
            await _context.Documents.AddAsync(document);
        }

        public async Task RemoveAsync(Document document)
        {
            _context.Documents.Remove(document);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
