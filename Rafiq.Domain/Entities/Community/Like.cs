using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Community
{

    public class Like : BaseEntity
    {
        public Guid PostId { get; set; }
        public Post Post { get; set; } = null!;
        public Guid MotherProfileId { get; set; }
        public MotherProfile MotherProfile { get; set; } = null!;
    }
}
