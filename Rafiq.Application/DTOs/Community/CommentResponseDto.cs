using System;
using System.Collections.Generic;

namespace Rafiq.Application.DTOs.Community
{
    public class CommentResponseDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;

        public int LikeCount { get; set; }
        
        public Guid MotherProfileId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorImageUrl { get; set; }

        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty; // e.g. "1h" or "yesterday"

        public bool IsLikedByMe { get; set; }

        // Indicates if this is a reply to another comment
        public Guid? ParentCommentId { get; set; }

        // Contains nested replies
        public List<CommentResponseDto> Replies { get; set; } = new List<CommentResponseDto>();
    }
}
