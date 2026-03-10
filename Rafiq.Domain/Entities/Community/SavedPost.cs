using Rafiq.Domain.Entities.Common;
using System;

namespace Rafiq.Domain.Entities.Community
{
    public class SavedPost : BaseEntity
    {
        public Guid PostId { get; set; }
        public Post Post { get; set; } = null!;

        public Guid MotherProfileId { get; set; }
        public Users.MotherProfile MotherProfile { get; set; } = null!;
    }
}
