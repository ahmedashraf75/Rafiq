using Rafiq.Application.DTOs;
public interface IArticleService
{
    Task<IEnumerable<ArticleResponseDto>> GetAllArticlesAsync(string? category);
    Task<ArticleResponseDto> GetArticleByIdAsync(int id);
}