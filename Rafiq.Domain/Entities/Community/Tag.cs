using Rafiq.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Community
{
    public class Tag: BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}
