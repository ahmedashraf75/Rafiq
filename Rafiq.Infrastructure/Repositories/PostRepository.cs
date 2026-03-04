using Microsoft.EntityFrameworkCore;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Domain.Entities.Community;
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

        public async Task<List<Post>> GetPagedPostsAsync(int pageNumber, int pageSize)
        {
            var skip = (pageNumber - 1) * pageSize;

            return await _context.Posts
                .OrderByDescending(p => p.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
