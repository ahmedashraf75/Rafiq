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

        public async Task<Post> CreatePostAsync(CreatePostDto dto, Guid motherId)
        {
            string? imagePath = null;

            if (dto.Image != null)
            {
                imagePath = await _fileStorage.SaveFileAsync(dto.Image, "posts");
            }

            var newPost = new Post
            {
                Title = dto.Title,
                Content = dto.Content,
                TagId = dto.TagId,
                MotherProfileId = motherId,
                ImageUrl = imagePath,
                LikeCount = 0
            };
            // We use the repository to save. The service does not know about SQL.
            await _postRepository.AddAsync(newPost);
            await _postRepository.SaveChangesAsync();
            return newPost;
        }

        public async Task<List<Post>> GetFeedAsync(int pageNumber, int pageSize)
        {
            return await _postRepository.GetPagedPostsAsync(pageNumber, pageSize);
        }
    }
}
