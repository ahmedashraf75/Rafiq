using Rafiq.Application.DTOs.General;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IArticleService
    {
        Task<IEnumerable<ArticleResponseDto>> GetAllArticlesAsync();
        Task<ArticleResponseDto?> GetArticleByIdAsync(Guid id);
        Task<IEnumerable<ArticleResponseDto>> GetPregnancyArticlesAsync();
        Task<IEnumerable<ArticleResponseDto>> GetArticlesByTrimesterAsync(int trimester);
        Task<IEnumerable<ArticleResponseDto>> GetArticlesByCategoryAsync(string category);
        Task<ArticleResponseDto> CreateArticleAsync(CreateArticleDto dto);
        Task<bool> DeleteArticleAsync(Guid id);
    }
}
