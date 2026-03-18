using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rafiq.Application.Common.Authorization;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Community;
using Rafiq.Domain.Enums;
using System.Security.Claims;

namespace Rafiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Uncomment this when you want to lock the endpoints behind login
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;
        private readonly IMotherProfileRepository _motherProfileRepo;

        public PostsController(IPostService postService, IMotherProfileRepository motherProfileRepo)
        {
            _postService = postService;
            _motherProfileRepo = motherProfileRepo;
        }

        private async Task<Guid> GetMotherIdAsync()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdString, out Guid parsedId))
            {
                var profile = await _motherProfileRepo.GetByUserIdAsync(parsedId);
                if (profile != null) return profile.Id;
            }
            return Guid.Empty;
        }




        [HttpGet("feed")]
        public async Task<IActionResult> GetFeed([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] PostType? type = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 50) pageSize = 10;
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });

            var posts = await _postService.GetFeedAsync(pageNumber, pageSize, type, motherId);

            return Ok(new { status = "Success", page = pageNumber, size = pageSize, data = posts });
        }




        [HttpGet("saved")]
        public async Task<IActionResult> GetSavedPosts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 50) pageSize = 10;
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });

            var posts = await _postService.GetSavedPostsAsync(motherId, pageNumber, pageSize);
            return Ok(new { status = "Success", page = pageNumber, size = pageSize, data = posts });
        }

        [HttpPost("{id}/toggle-save")]
        public async Task<IActionResult> ToggleSave(Guid id)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });
            await _postService.ToggleSaveAsync(id, motherId);
            return Ok(new { status = "Success", message = "Bookmark toggled successfully." });
        }




        [HttpPost("create")]
        public async Task<IActionResult> CreatePost([FromForm] CreatePostDto dto)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });
            var newPost = await _postService.CreatePostAsync(dto, motherId);
            return Ok(new { status = "Success", message = "Post created.", data = newPost });
        }

        [HttpPost("create-experience")]
        public async Task<IActionResult> CreateExperience([FromBody] CreateExperienceDto dto)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });
            var newExperience = await _postService.CreateExperienceAsync(dto, motherId);
            return Ok(new { status = "Success", message = "Experience created.", data = newExperience });
        }





        [HttpPost("{id}/toggle-like")]
        public async Task<IActionResult> ToggleLike(Guid id)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });
            await _postService.ToggleLikeAsync(id, motherId);
            return Ok(new { status = "Success", message = "Like toggled successfully." });
        }

        [HttpPost("comments/{id}/toggle-like")]
        public async Task<IActionResult> ToggleCommentLike(Guid id)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });
            await _postService.ToggleCommentLikeAsync(id, motherId);
            return Ok(new { status = "Success", message = "Comment like toggled successfully." });
        }








        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments(Guid id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });

            var comments = await _postService.GetPostCommentsAsync(id, pageNumber, pageSize, motherId);
            return Ok(new { status = "Success", data = comments });
        }

        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddComment(Guid id, [FromBody] CreateCommentDto dto)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });
            var comment = await _postService.CreateCommentAsync(id, dto, motherId);
            return Ok(new { status = "Success", message = "Comment added successfully.", data = comment });
        }

        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(Guid id)
        {
            var deleted = await _postService.DeletePostAsAdminAsync(id);
            if (!deleted)
            {
                return NotFound(new { status = "Error", message = "Post not found." });
            }

            return Ok(new { status = "Success", message = "Post and related comments deleted." });
        }

    }
}
