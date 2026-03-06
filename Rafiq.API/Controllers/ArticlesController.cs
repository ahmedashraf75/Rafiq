using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticlesController : ControllerBase
    {
        private readonly IArticleService _articleService;

        public ArticlesController(IArticleService articleService)
        {
            _articleService = articleService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ArticleResponseDto>>> GetArticles([FromQuery] string category)
        {
            var articles = await _articleService.GetAllArticlesAsync(category);
            return Ok(articles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ArticleResponseDto>> GetArticle(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null) return NotFound();
            return Ok(article);
        }
    }
}