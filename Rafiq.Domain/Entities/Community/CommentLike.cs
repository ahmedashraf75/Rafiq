using Rafiq.Domain.Entities.Common;
using System;

namespace Rafiq.Domain.Entities.Community
{
    public class CommentLike : BaseEntity
    {
        public Guid CommentId { get; set; }
        public Comment Comment { get; set; } = null!;

        public Guid MotherProfileId { get; set; }
        public Users.MotherProfile MotherProfile { get; set; } = null!;
    }
}
