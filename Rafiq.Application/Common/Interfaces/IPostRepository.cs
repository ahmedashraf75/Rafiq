using Microsoft.EntityFrameworkCore;
using Rafiq.Domain.Entities.Community;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IPostRepository
    {

        Task AddAsync(Post post);
        Task SaveChangesAsync();
        Task<List<Post>> GetPagedPostsAsync(int pageNumber, int pageSize, PostType? type = null);
        Task<Post?> GetByIdAsync(Guid id);

        Task<Comment?> GetCommentByIdAsync(Guid id);
        Task AddCommentAsync(Comment comment);
        Task<List<Comment>> GetPostCommentsAsync(Guid postId, int pageNumber, int pageSize);
        Task<List<Comment>> GetCommentRepliesAsync(Guid parentCommentId, int pageNumber, int pageSize);

        Task AddLikeAsync(Like like);
        Task RemoveLikeAsync(Like like);
        Task<Like?> GetLikeAsync(Guid postId, Guid motherProfileId);

        Task AddSavedPostAsync(SavedPost savedPost);
        Task RemoveSavedPostAsync(SavedPost savedPost);
        Task<SavedPost?> GetSavedPostAsync(Guid postId, Guid motherProfileId);
        Task<List<Post>> GetSavedPostsAsync(Guid motherProfileId, int pageNumber, int pageSize);

        Task AddCommentLikeAsync(CommentLike like);
        Task RemoveCommentLikeAsync(CommentLike like);
        Task<CommentLike?> GetCommentLikeAsync(Guid commentId, Guid motherProfileId);

        // Admin operations
        Task<bool> DeletePostWithRelationsAsync(Guid postId);
        Task<bool> DeleteCommentWithRelationsAsync(Guid commentId);
    }
}
