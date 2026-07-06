using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.General;
using System;
using System.Threading.Tasks;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ArticlesController : ControllerBase
    {
        private readonly IArticleService _articleService;

        public ArticlesController(IArticleService articleService)
        {
            _articleService = articleService;
        }

        /// <summary>
        /// Get all active articles (pregnancy + postpartum).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllArticles()
        {
            var articles = await _articleService.GetAllArticlesAsync();
            return Ok(new { status = "Success", data = articles });
        }

        /// <summary>
        /// Get all pregnancy articles (all trimesters).
        /// </summary>
        [HttpGet("pregnancy")]
        public async Task<IActionResult> GetPregnancyArticles()
        {
            var articles = await _articleService.GetPregnancyArticlesAsync();
            return Ok(new { status = "Success", data = articles });
        }

        /// <summary>
        /// Get pregnancy articles filtered by trimester (1, 2, or 3).
        /// </summary>
        [HttpGet("trimester/{trimester:int}")]
        public async Task<IActionResult> GetByTrimester(int trimester)
        {
            if (trimester < 1 || trimester > 3)
            {
                return BadRequest(new
                {
                    status = "Error",
                    message = "Invalid trimester. Must be 1 (First), 2 (Second), or 3 (Third)."
                });
            }

            var articles = await _articleService.GetArticlesByTrimesterAsync(trimester);
            return Ok(new { status = "Success", data = articles });
        }

        /// <summary>
        /// Get articles filtered by category (e.g. "Nutrition", "Exercise", "Mental Health").
        /// </summary>
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return BadRequest(new { status = "Error", message = "Category cannot be empty." });
            }

            var articles = await _articleService.GetArticlesByCategoryAsync(category);
            return Ok(new { status = "Success", data = articles });
        }

        /// <summary>
        /// Get a single article by its ID.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
            {
                return NotFound(new { status = "Error", message = "Article not found." });
            }

            return Ok(new { status = "Success", data = article });
        }

        /// <summary>
        /// Admin-only: Create a new article.
        /// </summary>
        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpPost]
        public async Task<IActionResult> CreateArticle([FromBody] CreateArticleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var article = await _articleService.CreateArticleAsync(dto);
            return Ok(new { status = "Success", message = "Article created successfully.", data = article });
        }

        /// <summary>
        /// Admin-only: Delete an article by ID.
        /// </summary>
        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteArticle(Guid id)
        {
            var deleted = await _articleService.DeleteArticleAsync(id);
            if (!deleted)
            {
                return NotFound(new { status = "Error", message = "Article not found." });
            }

            return Ok(new { status = "Success", message = "Article deleted successfully." });
        }
    }
}
