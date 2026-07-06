using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.General;
using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rafiq.Application.Services.General
{
    public class ArticleService : IArticleService
    {
        private readonly IArticleRepository _articleRepository;

        public ArticleService(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<IEnumerable<ArticleResponseDto>> GetAllArticlesAsync()
        {
            var articles = await _articleRepository.GetAllArticlesAsync();
            return articles.Where(a => a.IsActive).Select(MapToDto);
        }

        public async Task<ArticleResponseDto?> GetArticleByIdAsync(Guid id)
        {
            var article = await _articleRepository.GetArticleByIdAsync(id);
            if (article == null || !article.IsActive) return null;
            return MapToDto(article);
        }

        public async Task<IEnumerable<ArticleResponseDto>> GetPregnancyArticlesAsync()
        {
            var articles = await _articleRepository.GetPregnancyArticlesAsync();
            return articles.Where(a => a.IsActive).Select(MapToDto);
        }

        public async Task<IEnumerable<ArticleResponseDto>> GetArticlesByTrimesterAsync(int trimester)
        {
            if (!Enum.IsDefined(typeof(Trimester), trimester))
            {
                return Enumerable.Empty<ArticleResponseDto>();
            }

            var trimesterEnum = (Trimester)trimester;
            var articles = await _articleRepository.GetArticlesByTrimesterAsync(trimesterEnum);
            return articles.Where(a => a.IsActive).Select(MapToDto);
        }

        public async Task<IEnumerable<ArticleResponseDto>> GetArticlesByCategoryAsync(string category)
        {
            var articles = await _articleRepository.GetArticlesByCategoryAsync(category);
            return articles.Where(a => a.IsActive).Select(MapToDto);
        }

        public async Task<ArticleResponseDto> CreateArticleAsync(CreateArticleDto dto)
        {
            Trimester? trimester = null;
            if (dto.TargetTrimester.HasValue && Enum.IsDefined(typeof(Trimester), dto.TargetTrimester.Value))
            {
                trimester = (Trimester)dto.TargetTrimester.Value;
            }

            var article = new Article
            {
                TitleEn = dto.TitleEn,
                TitleAr = dto.TitleAr,
                SummaryEn = dto.SummaryEn,
                SummaryAr = dto.SummaryAr,
                ContentEn = dto.ContentEn,
                ContentAr = dto.ContentAr,
                ImageUrl = dto.ImageUrl,
                Category = dto.Category,
                ReadTimeMinutes = dto.ReadTimeMinutes,
                IsGeneral = dto.IsGeneral,
                IsPregnancyArticle = dto.IsPregnancyArticle,
                TargetTrimester = trimester,
                TargetRiskLevel = dto.TargetRiskLevel,
                IsActive = true
            };

            await _articleRepository.AddArticleAsync(article);
            await _articleRepository.SaveChangesAsync();

            return MapToDto(article);
        }

        public async Task<bool> DeleteArticleAsync(Guid id)
        {
            return await _articleRepository.DeleteArticleAsync(id);
        }

        private static ArticleResponseDto MapToDto(Article article)
        {
            return new ArticleResponseDto
            {
                Id = article.Id,
                TitleEn = article.TitleEn,
                TitleAr = article.TitleAr,
                SummaryEn = article.SummaryEn,
                SummaryAr = article.SummaryAr,
                ContentEn = article.ContentEn,
                ContentAr = article.ContentAr,
                ImageUrl = article.ImageUrl,
                Category = article.Category,
                ReadTimeMinutes = article.ReadTimeMinutes,
                IsPregnancyArticle = article.IsPregnancyArticle,
                TargetTrimester = article.TargetTrimester.HasValue ? (int?)article.TargetTrimester.Value : null,
                TargetRiskLevel = article.TargetRiskLevel,
                IsGeneral = article.IsGeneral,
                CreatedAt = article.CreatedAt
            };
        }
    }
}
