using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.General
{
    public class Notification: BaseEntity
    {
        public string Title { get; set; } = string.Empty;   // "Vaccine Alert"
        public string Message { get; set; } = string.Empty; // "Tomorrow is the Polio shot for Leo."
        public bool IsRead { get; set; } = false;






        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;



        // Example: "Vaccination", "Post", "CryRecording"
        public string? RelatedEntityType { get; set; }

        // Example: The specific ID of that vaccination or post
        public Guid? RelatedEntityId { get; set; }
    }
}
