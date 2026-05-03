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
    [Authorize]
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

        // ======================== USER SELF-DELETE ENDPOINTS ========================

        /// <summary>
        /// Delete your own post. Only the post author can delete it.
        /// Returns 403 if you try to delete someone else's post.
        /// </summary>
        [HttpDelete("my/{id}")]
        public async Task<IActionResult> DeleteMyPost(Guid id)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });

            var deleted = await _postService.DeleteOwnPostAsync(id, motherId);
            if (!deleted)
            {
                return Forbid();
            }

            return Ok(new { status = "Success", message = "Your post has been deleted." });
        }

        /// <summary>
        /// Delete your own comment. Only the comment author can delete it.
        /// Returns 403 if you try to delete someone else's comment.
        /// </summary>
        [HttpDelete("comments/my/{commentId}")]
        public async Task<IActionResult> DeleteMyComment(Guid commentId)
        {
            var motherId = await GetMotherIdAsync();
            if (motherId == Guid.Empty) return Unauthorized(new { status = "Error", message = "Mother profile not found for this account." });

            var deleted = await _postService.DeleteOwnCommentAsync(commentId, motherId);
            if (!deleted)
            {
                return Forbid();
            }

            return Ok(new { status = "Success", message = "Your comment has been deleted." });
        }

        // ======================== ADMIN ENDPOINTS ========================

        /// <summary>
        /// Admin-only: Delete any post and all its related data (comments, likes, saved posts).
        /// </summary>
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

        /// <summary>
        /// Admin-only: Delete any comment and all its replies and likes.
        /// </summary>
        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpDelete("comments/{commentId}")]
        public async Task<IActionResult> DeleteComment(Guid commentId)
        {
            var deleted = await _postService.DeleteCommentAsAdminAsync(commentId);
            if (!deleted)
            {
                return NotFound(new { status = "Error", message = "Comment not found." });
            }

            return Ok(new { status = "Success", message = "Comment and related replies deleted." });
        }

        /// <summary>
        /// Admin-only: Get all posts with pagination (no mother profile required).
        /// </summary>
        [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
        [HttpGet("admin/all")]
        public async Task<IActionResult> AdminGetAllPosts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] PostType? type = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var posts = await _postService.GetAllPostsForAdminAsync(pageNumber, pageSize, type);
            return Ok(new { status = "Success", page = pageNumber, size = pageSize, data = posts });
        }

    }
}
