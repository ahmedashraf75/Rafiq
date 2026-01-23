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





        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public Tag Tag { get; set; } = null!;
        public Guid TagId { get; set; }
        public Guid MotherProfileId { get; set; }
        public MotherProfile MotherProfile { get; set; } = null!;
    }
}
