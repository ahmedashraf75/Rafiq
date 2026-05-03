using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.DTOs.Community;
using Rafiq.Domain.Entities.Community;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Services.Community
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IFileStorageService _fileStorage;

        public PostService(IPostRepository postRepository, IFileStorageService fileStorage)
        {
            _postRepository = postRepository;
            _fileStorage = fileStorage;
        }

        // Done
        public async Task<PostResponseDto> CreatePostAsync(CreatePostDto dto, Guid motherId)
        {
            string? imagePath = null;
            if (dto.Image != null)
                imagePath = await _fileStorage.SaveFileAsync(dto.Image, "posts");

            var newPost = new Post
            {
                Type = Domain.Enums.PostType.Normal,
                Title = dto.Title ?? string.Empty,
                Content = dto.Content ?? string.Empty,
                TagId = dto.TagId,
                MotherProfileId = motherId,
                ImageUrl = imagePath,
                LikeCount = 0
            };

            await _postRepository.AddAsync(newPost);
            await _postRepository.SaveChangesAsync();

            // Fetch to get MotherProfile fully populated for response mapping
            var createdPost = await _postRepository.GetByIdAsync(newPost.Id);
            return MapToPostResponseDto(createdPost!, motherId);
        }

        // Done
        public async Task<PostResponseDto> CreateExperienceAsync(CreateExperienceDto dto, Guid motherId)
        {
            var newPost = new Post
            {
                Type = Domain.Enums.PostType.Experience,
                Title = dto.Challenge,
                Content = dto.Solution,
                MotherProfileId = motherId,
                LikeCount = 0
            };

            await _postRepository.AddAsync(newPost);
            await _postRepository.SaveChangesAsync();

            var createdPost = await _postRepository.GetByIdAsync(newPost.Id);

            return MapToPostResponseDto(createdPost!, motherId);
            //maptopostresponsedto returns to you the post response dto with all the necessary information
            //including author name, time ago, and whether it's liked/saved by the requesting user.
            //This way, the frontend can immediately display the newly created experience post in the feed
            //without needing an additional fetch.
        }


        public async Task<List<PostResponseDto>> GetFeedAsync(int pageNumber, int pageSize, Domain.Enums.PostType? type, Guid motherId)
        {
            var posts = await _postRepository.GetPagedPostsAsync(pageNumber, pageSize, type);
            return posts.Select(p => MapToPostResponseDto(p, motherId)).ToList();
        }

        public async Task<List<PostResponseDto>> GetSavedPostsAsync(Guid motherId, int pageNumber, int pageSize)
        {
            var posts = await _postRepository.GetSavedPostsAsync(motherId, pageNumber, pageSize);
            return posts.Select(p => MapToPostResponseDto(p, motherId)).ToList();
        }

        public async Task ToggleLikeAsync(Guid postId, Guid motherId)
        {
            // GetLikeAsync is used here to check if the user has already liked the post.
            // It returns null if no like exists, which indicates that we should add a new like.
            // If it returns a Like object, it means the user has already liked the post, and we should remove that like.
            var like = await _postRepository.GetLikeAsync(postId, motherId);
            //GetbyIdAsync is used here to fetch the post along with its current like count and other details.
            //This is necessary because we need to update the like count on the post entity after toggling the like.
            var post = await _postRepository.GetByIdAsync(postId);

            if (post == null) throw new Exception("Post not found");

            if (like == null)
            {
                await _postRepository.AddLikeAsync(new Like { PostId = postId, MotherProfileId = motherId });
                post.LikeCount++;
            }
            else
            {
                await _postRepository.RemoveLikeAsync(like);
                post.LikeCount--;
            }
            await _postRepository.SaveChangesAsync();
        }

        public async Task ToggleSaveAsync(Guid postId, Guid motherId)
        {
            var savedPost = await _postRepository.GetSavedPostAsync(postId, motherId);
            if (savedPost == null)
            {
                await _postRepository.AddSavedPostAsync(new SavedPost { PostId = postId, MotherProfileId = motherId });
            }
            else
            {
                await _postRepository.RemoveSavedPostAsync(savedPost);
            }
            await _postRepository.SaveChangesAsync();
        }

        public async Task<CommentResponseDto> CreateCommentAsync(Guid postId, CreateCommentDto dto, Guid motherId)
        {
            var comment = new Comment
            {
                PostId = postId,
                MotherProfileId = motherId,
                Content = dto.Content,
                ParentCommentId = dto.ParentCommentId,
                LikeCount = 0
            };

            await _postRepository.AddCommentAsync(comment);
            await _postRepository.SaveChangesAsync();

            var createdComment = await _postRepository.GetCommentByIdAsync(comment.Id);
            return MapToCommentResponseDto(createdComment!, motherId);
        }

        public async Task<List<CommentResponseDto>> GetPostCommentsAsync(Guid postId, int pageNumber, int pageSize, Guid motherId)
        {

            var comments = await _postRepository.GetPostCommentsAsync(postId, pageNumber, pageSize);
            var dtoList = new List<CommentResponseDto>();

            foreach(var c in comments)
            {
                var dto = MapToCommentResponseDto(c, motherId);
                // Load First Level Replies (Assuming UI shows "Show 1 more reply")
                var replies = await _postRepository.GetCommentRepliesAsync(c.Id, 1, 3);
                dto.Replies = replies.Select(r => MapToCommentResponseDto(r, motherId)).ToList();
                dtoList.Add(dto);
            }
            return dtoList;
        }

        public async Task ToggleCommentLikeAsync(Guid commentId, Guid motherId)
        {
            var like = await _postRepository.GetCommentLikeAsync(commentId, motherId);
            var comment = await _postRepository.GetCommentByIdAsync(commentId);
            if (comment == null) throw new Exception("Comment not found");

            if(like == null)
            {
                await _postRepository.AddCommentLikeAsync(new CommentLike { CommentId = commentId, MotherProfileId = motherId });
                comment.LikeCount++;
            }
            else
            {
                await _postRepository.RemoveCommentLikeAsync(like);
                comment.LikeCount--;
            }
            await _postRepository.SaveChangesAsync();
        }

        // ======================== USER OPERATIONS (ownership-checked) ========================

        /// <summary>
        /// Allows a user to delete their own post only.
        /// Verifies that the post belongs to the requesting mother before deleting.
        /// </summary>
        public async Task<bool> DeleteOwnPostAsync(Guid postId, Guid motherId)
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null) return false;

            // Ownership check: only the post author can delete their own post
            if (post.MotherProfileId != motherId) return false;

            return await _postRepository.DeletePostWithRelationsAsync(postId);
        }

        /// <summary>
        /// Allows a user to delete their own comment only.
        /// Verifies that the comment belongs to the requesting mother before deleting.
        /// </summary>
        public async Task<bool> DeleteOwnCommentAsync(Guid commentId, Guid motherId)
        {
            var comment = await _postRepository.GetCommentByIdAsync(commentId);
            if (comment == null) return false;

            // Ownership check: only the comment author can delete their own comment
            if (comment.MotherProfileId != motherId) return false;

            return await _postRepository.DeleteCommentWithRelationsAsync(commentId);
        }

        // ======================== ADMIN OPERATIONS (no ownership check) ========================

        public async Task<bool> DeletePostAsAdminAsync(Guid postId)
        {
            return await _postRepository.DeletePostWithRelationsAsync(postId);
        }

        public async Task<bool> DeleteCommentAsAdminAsync(Guid commentId)
        {
            return await _postRepository.DeleteCommentWithRelationsAsync(commentId);
        }

        public async Task<List<PostResponseDto>> GetAllPostsForAdminAsync(int pageNumber, int pageSize, Domain.Enums.PostType? type)
        {
            var posts = await _postRepository.GetPagedPostsAsync(pageNumber, pageSize, type);
            // Admin view: use Guid.Empty since admin doesn't have a mother profile - 
            // IsLikedByMe/IsSavedByMe will always be false for admin.
            return posts.Select(p => MapToPostResponseDto(p, Guid.Empty)).ToList();
        }

        // --- Private Mapping Helpers ---
        private PostResponseDto MapToPostResponseDto(Post post, Guid requestUserId)
        {
            var timeSpan = DateTime.UtcNow - post.CreatedAt;
            var timeAgo = timeSpan.TotalHours < 24 ? $"{(int)timeSpan.TotalHours}h ago" : $"{(int)timeSpan.TotalDays}d ago";
            if (timeSpan.TotalHours < 1) timeAgo = $"{(int)timeSpan.TotalMinutes}m ago";

            var authorName = post.MotherProfile != null ? $"{post.MotherProfile.User?.FirstName} {post.MotherProfile.User?.LastName}" : "Unknown";

            return new PostResponseDto
            {
                Id = post.Id,
                Type = post.Type,
                TitleOrChallenge = post.Type == Domain.Enums.PostType.Experience ? post.Title : null,
                ContentOrSolution = post.Content,
                ImageUrl = post.ImageUrl,
                LikeCount = post.LikeCount,
                CommentCount = post.Comments?.Count ?? 0,
                MotherProfileId = post.MotherProfileId,
                AuthorName = authorName,
                AuthorImageUrl = null, // Future
                CreatedAt = post.CreatedAt,
                TimeAgo = timeAgo,
                IsLikedByMe = post.Likes?.Any(l => l.MotherProfileId == requestUserId) ?? false,
                IsSavedByMe = post.SavedByUsers?.Any(s => s.MotherProfileId == requestUserId) ?? false
            };
        }

        private CommentResponseDto MapToCommentResponseDto(Comment comment, Guid requestUserId)
        {
            var timeSpan = DateTime.UtcNow - comment.CreatedAt;
            var timeAgo = timeSpan.TotalHours < 24 ? $"{(int)timeSpan.TotalHours}h" : $"{(int)timeSpan.TotalDays}d";

            var authorName = comment.MotherProfile != null ? $"{comment.MotherProfile.User?.FirstName} {comment.MotherProfile.User?.LastName}" : "Unknown";

            return new CommentResponseDto
            {
                Id = comment.Id,
                Content = comment.Content,
                LikeCount = comment.LikeCount,
                MotherProfileId = comment.MotherProfileId,
                AuthorName = authorName,
                AuthorImageUrl = null,
                CreatedAt = comment.CreatedAt,
                TimeAgo = timeAgo,
                IsLikedByMe = comment.Likes?.Any(l => l.MotherProfileId == requestUserId) ?? false,
                ParentCommentId = comment.ParentCommentId
            };
        }
    }
}
