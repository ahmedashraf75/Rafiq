using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IArticleRepository
    {
        Task<IEnumerable<Article>> GetAllArticlesAsync();
        Task<Article?> GetArticleByIdAsync(Guid id);
        Task<IEnumerable<Article>> GetArticlesByTrimesterAsync(Trimester trimester);
        Task<IEnumerable<Article>> GetArticlesByCategoryAsync(string category);
        Task<IEnumerable<Article>> GetPregnancyArticlesAsync();
        Task AddArticleAsync(Article article);
        Task<bool> DeleteArticleAsync(Guid id);
        Task SaveChangesAsync();
    }
}
