using Rafiq.Application.DTOs.Community;
using Rafiq.Domain.Entities.Community;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IPostService
    {
        Task<PostResponseDto> CreatePostAsync(CreatePostDto dto, Guid motherId);
        Task<PostResponseDto> CreateExperienceAsync(CreateExperienceDto dto, Guid motherId);
        Task<List<PostResponseDto>> GetFeedAsync(int pageNumber, int pageSize, Domain.Enums.PostType? type, Guid motherId);
        Task<List<PostResponseDto>> GetSavedPostsAsync(Guid motherId, int pageNumber, int pageSize);
        
        Task ToggleLikeAsync(Guid postId, Guid motherId);
        Task ToggleSaveAsync(Guid postId, Guid motherId);

        Task<CommentResponseDto> CreateCommentAsync(Guid postId, CreateCommentDto dto, Guid motherId);
        Task<List<CommentResponseDto>> GetPostCommentsAsync(Guid postId, int pageNumber, int pageSize, Guid motherId);
        Task ToggleCommentLikeAsync(Guid commentId, Guid motherId);
        Task<bool> DeletePostAsAdminAsync(Guid postId);
    }
}
