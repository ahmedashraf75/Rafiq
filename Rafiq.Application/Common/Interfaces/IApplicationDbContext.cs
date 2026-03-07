using Microsoft.EntityFrameworkCore;
using Rafiq.Domain.Entities.General;

public interface IApplicationDbContext
{
    DbSet<Article> Articles { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}