using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Application.DTOs.Community
{
    public class PostResponseDto
    {
        public Guid Id { get; set; }
        public PostType Type { get; set; }

        // UI for normal post: User details + Caption   + Image
        // UI for experience:  User details + Challenge + Solution
        public string? TitleOrChallenge { get; set; }
        public string? ContentOrSolution { get; set; }
        public string? ImageUrl { get; set; }

        public int LikeCount { get; set; }
        public int CommentCount { get; set; }

        // Identifies the Mother Profile of the Author
        public Guid MotherProfileId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorImageUrl { get; set; } // Currently users may not have images but added for future UI support

        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty; // e.g. "2days ago"

        public bool IsLikedByMe { get; set; }
        public bool IsSavedByMe { get; set; }
    }
}
