using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Rafiq.Application.DTOs;
using Rafiq.Domain.Interfaces;
using Rafiq.Domain.Entities.General;
using Rafiq.Application.Common.Interfaces;
namespace Rafiq.Application.Services
{
    public class ArticleService : IArticleService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public ArticleService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ArticleResponseDto>> GetAllArticlesAsync(string category)
        {
            var articles = await _context.Articles
                .Where(a => a.IsActive && a.Category == category)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ArticleResponseDto>>(articles);
        }

        public async Task<ArticleResponseDto> GetArticleByIdAsync(int id)
        {
            var article = await _context.Articles
                .FirstOrDefaultAsync(a => a.Id == id && a.IsActive);

            return _mapper.Map<ArticleResponseDto>(article);
        }
    }
}