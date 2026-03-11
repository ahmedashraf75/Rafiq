using Microsoft.EntityFrameworkCore;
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
    }
}
