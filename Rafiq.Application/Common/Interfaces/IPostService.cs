using Rafiq.Application.DTOs.Community;
using Rafiq.Domain.Entities.Community;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Common.Interfaces
{
    public interface IPostService
    {
        Task<Post> CreatePostAsync(CreatePostDto dto, Guid motherId);
        Task<List<Post>> GetFeedAsync(int pageNumber, int pageSize);


    }
}
