using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Community
{
    public class Comment:BaseEntity
    {
        public string Content { get; set; } = string.Empty;
        
        // For nested replies (self-referencing)
        public Guid? ParentCommentId { get; set; }
        public Comment? ParentComment { get; set; }
        public ICollection<Comment> Replies { get; set; } = new List<Comment>();

        // when you see two nav props and two foreign keys, so it indicates that you have two paths to delete the entity
        // so please be careful and use cascade delete only on one path
        public Guid PostId { get; set; }
        public Post Post { get; set; } = null!;
        public Guid MotherProfileId { get; set; }
        public MotherProfile MotherProfile { get; set; } = null!;
        public int LikeCount { get; set; } = 0;
        public ICollection<CommentLike> Likes { get; set; } = new List<CommentLike>();
    }
}
