using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using System;

namespace Rafiq.Domain.Entities.General
{
    public class Document : BaseEntity
    {
        public Guid MotherProfileId { get; set; }
        public MotherProfile MotherProfile { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? FileUrl { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}
