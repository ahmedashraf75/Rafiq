using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Community;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController: ControllerBase
    {
        private readonly IPostService _postService;
        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePost([FromForm] CreatePostDto dto)
        {
            // We use a temporary fake ID until you add the login token later
            Guid motherId = Guid.Parse("2ea07a0e-d971-4b03-94c9-fe5d68f04cd9");

            var newPost = await _postService.CreatePostAsync(dto, motherId);

            return Ok(new
            {
                status = "Success",
                message = "Post created successfully.",
                postId = newPost.Id
            });
        }



        [HttpGet("feed")]
        public async Task<IActionResult> GetFeed([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            // Security checks so the database does not crash
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 50) pageSize = 10;

            var posts = await _postService.GetFeedAsync(pageNumber, pageSize);

            return Ok(new
            {
                status = "Success",
                page = pageNumber,
                size = pageSize,
                data = posts
            });
        }

    }

}
