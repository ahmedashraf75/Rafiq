using Rafiq.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IDocumentRepository
    {
        Task<Document?> GetByIdAsync(Guid id);
        Task<List<Document>> GetAllByMotherIdAsync(Guid motherId);
        Task AddAsync(Document document);
        Task RemoveAsync(Document document);
        Task SaveChangesAsync();
    }
}
