using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Community;
using Rafiq.Domain.Enums;
using Rafiq.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Infrastructure.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly ApplicationDbContext _context;

        public PostRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Post post)
        {
            await _context.Posts.AddAsync(post);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Post>> GetPagedPostsAsync(int pageNumber, int pageSize, PostType? type = null)
        {
            var skip = (pageNumber - 1) * pageSize;

            var query = _context.Posts
                .Include(p => p.MotherProfile)
                .Include(p => p.Comments)
                .Include(p => p.Likes)
                .Include(p => p.SavedByUsers)
                .AsQueryable();

            if (type.HasValue)
            {
                query = query.Where(p => p.Type == type.Value);
            }

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();
        }


        public async Task<Post?> GetByIdAsync(Guid id)
        {
            return await _context.Posts
                .Include(p => p.MotherProfile)
                .Include(p => p.Comments)
                .Include(p => p.Likes)
                .Include(p => p.SavedByUsers)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Comment?> GetCommentByIdAsync(Guid id)
        {
            return await _context.Comments
                .Include(c => c.MotherProfile)
                .Include(c => c.Likes)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddCommentAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
        }

        public async Task<List<Comment>> GetPostCommentsAsync(Guid postId, int pageNumber, int pageSize)
        {
            var skip = (pageNumber - 1) * pageSize;
            return await _context.Comments
                .Include(c => c.MotherProfile)
                .Include(c => c.Likes)
                .Include(c => c.Replies) // Only get counts of replies or full replies?
                .Where(c => c.PostId == postId && c.ParentCommentId == null) // Top-level only
                .OrderByDescending(c => c.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<Comment>> GetCommentRepliesAsync(Guid parentCommentId, int pageNumber, int pageSize)
        {
            var skip = (pageNumber - 1) * pageSize;
            return await _context.Comments
                .Include(c => c.MotherProfile)
                .Include(c => c.Likes)
                .Where(c => c.ParentCommentId == parentCommentId)
                .OrderBy(c => c.CreatedAt) // Replies usually chronologically asc
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task AddLikeAsync(Like like) { await _context.Likes.AddAsync(like); }
        public async Task RemoveLikeAsync(Like like) { _context.Likes.Remove(like); await Task.CompletedTask; }
        public async Task<Like?> GetLikeAsync(Guid postId, Guid motherProfileId) 
        { 
            return await _context.Likes.FirstOrDefaultAsync(l => l.PostId == postId && l.MotherProfileId == motherProfileId); 
        }

        public async Task AddSavedPostAsync(SavedPost savedPost) { await _context.SavedPosts.AddAsync(savedPost); }
        public async Task RemoveSavedPostAsync(SavedPost savedPost) { _context.SavedPosts.Remove(savedPost); await Task.CompletedTask; }
        public async Task<SavedPost?> GetSavedPostAsync(Guid postId, Guid motherProfileId)
        {
            return await _context.SavedPosts.FirstOrDefaultAsync(s => s.PostId == postId && s.MotherProfileId == motherProfileId);
        }

        public async Task<List<Post>> GetSavedPostsAsync(Guid motherProfileId, int pageNumber, int pageSize)
        {
            var skip = (pageNumber - 1) * pageSize;
            return await _context.SavedPosts.Where(s => s.MotherProfileId == motherProfileId)
                .Include(s => s.Post)
                    .ThenInclude(p => p.MotherProfile)


                .Include(s => s.Post)
                    .ThenInclude(p => p.Comments)


                .Include(s => s.Post)
                    .ThenInclude(p => p.Likes)


                .OrderByDescending(s => s.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .Select(s => s.Post)
                .ToListAsync();
        }

        public async Task AddCommentLikeAsync(CommentLike like) { await _context.CommentLikes.AddAsync(like); }
        public async Task RemoveCommentLikeAsync(CommentLike like) { _context.CommentLikes.Remove(like); await Task.CompletedTask; }
        public async Task<CommentLike?> GetCommentLikeAsync(Guid commentId, Guid motherProfileId)
        {
            return await _context.CommentLikes.FirstOrDefaultAsync(c => c.CommentId == commentId && c.MotherProfileId == motherProfileId);
        }

        public async Task<bool> DeletePostWithRelationsAsync(Guid postId)
        {
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId);
            if (post == null)
            {
                return false;
            }

            IDbContextTransaction? transaction = null;
            if (_context.Database.IsRelational())
            {
                transaction = await _context.Database.BeginTransactionAsync();
            }

            try
            {
                var comments = await _context.Comments
                    .Where(c => c.PostId == postId)
                    .Select(c => new { c.Id, c.ParentCommentId })
                    .ToListAsync();

                if (comments.Count > 0)
                {
                    var commentIds = comments.Select(c => c.Id).ToList();

                    var commentLikes = await _context.CommentLikes
                        .Where(cl => commentIds.Contains(cl.CommentId))
                        .ToListAsync();

                    if (commentLikes.Count > 0)
                    {
                        _context.CommentLikes.RemoveRange(commentLikes);
                        await _context.SaveChangesAsync();
                    }

                    var byId = comments.ToDictionary(c => c.Id, c => c.ParentCommentId);
                    var orderedCommentIds = comments
                        .OrderByDescending(c => GetDepth(c.Id, byId))
                        .Select(c => c.Id)
                        .ToList();

                    foreach (var commentId in orderedCommentIds)
                    {
                        var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
                        if (comment != null)
                        {
                            _context.Comments.Remove(comment);
                            await _context.SaveChangesAsync();
                        }
                    }
                }

                var likes = await _context.Likes.Where(l => l.PostId == postId).ToListAsync();
                if (likes.Count > 0)
                {
                    _context.Likes.RemoveRange(likes);
                }

                var savedPosts = await _context.SavedPosts.Where(s => s.PostId == postId).ToListAsync();
                if (savedPosts.Count > 0)
                {
                    _context.SavedPosts.RemoveRange(savedPosts);
                }

                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();

                if (transaction != null)
                {
                    await transaction.CommitAsync();
                }

                return true;
            }
            catch
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync();
                }

                throw;
            }
            finally
            {
                if (transaction != null)
                {
                    await transaction.DisposeAsync();
                }
            }
        }

        public async Task<bool> DeleteCommentWithRelationsAsync(Guid commentId)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (comment == null)
            {
                return false;
            }

            IDbContextTransaction? transaction = null;
            if (_context.Database.IsRelational())
            {
                transaction = await _context.Database.BeginTransactionAsync();
            }

            try
            {
                // Recursively collect all descendant comment IDs (replies of replies)
                var allCommentIds = new List<Guid>();
                await CollectDescendantCommentIds(commentId, allCommentIds);
                allCommentIds.Add(commentId); // Include the comment itself

                // Remove all comment likes for all collected comments
                var commentLikes = await _context.CommentLikes
                    .Where(cl => allCommentIds.Contains(cl.CommentId))
                    .ToListAsync();

                if (commentLikes.Count > 0)
                {
                    _context.CommentLikes.RemoveRange(commentLikes);
                    await _context.SaveChangesAsync();
                }

                // Delete comments from deepest to shallowest to respect FK constraints
                var allComments = await _context.Comments
                    .Where(c => allCommentIds.Contains(c.Id))
                    .Select(c => new { c.Id, c.ParentCommentId })
                    .ToListAsync();

                var byId = allComments.ToDictionary(c => c.Id, c => c.ParentCommentId);
                var orderedIds = allComments
                    .OrderByDescending(c => GetDepth(c.Id, byId))
                    .Select(c => c.Id)
                    .ToList();

                foreach (var id in orderedIds)
                {
                    var c = await _context.Comments.FirstOrDefaultAsync(x => x.Id == id);
                    if (c != null)
                    {
                        _context.Comments.Remove(c);
                        await _context.SaveChangesAsync();
                    }
                }

                if (transaction != null)
                {
                    await transaction.CommitAsync();
                }

                return true;
            }
            catch
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync();
                }

                throw;
            }
            finally
            {
                if (transaction != null)
                {
                    await transaction.DisposeAsync();
                }
            }
        }

        private async Task CollectDescendantCommentIds(Guid parentId, List<Guid> collected)
        {
            var childIds = await _context.Comments
                .Where(c => c.ParentCommentId == parentId)
                .Select(c => c.Id)
                .ToListAsync();

            foreach (var childId in childIds)
            {
                collected.Add(childId);
                await CollectDescendantCommentIds(childId, collected);
            }
        }

        private static int GetDepth(Guid commentId, Dictionary<Guid, Guid?> commentsById)
        {
            var depth = 0;
            var current = commentId;

            while (commentsById.TryGetValue(current, out var parentId) && parentId.HasValue)
            {
                depth++;
                current = parentId.Value;
            }

            return depth;
        }
    }
}
