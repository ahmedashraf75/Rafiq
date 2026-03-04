using Microsoft.EntityFrameworkCore;
using Rafiq.Domain.Entities.Community;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IPostRepository
    {

        Task AddAsync(Post post);
        Task SaveChangesAsync();
        Task<List<Post>> GetPagedPostsAsync(int pageNumber, int pageSize);    
    }
}
