using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Community
{
    public class Post: BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int LikeCount { get; set; } = 0;
        public Enums.PostType Type { get; set; } = Enums.PostType.Normal;




        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();
        public ICollection<SavedPost> SavedByUsers { get; set; } = new List<SavedPost>();
        public Tag? Tag { get; set; }
        public Guid? TagId { get; set; }
        public Guid MotherProfileId { get; set; }
        public MotherProfile MotherProfile { get; set; } = null!;
    }
}
