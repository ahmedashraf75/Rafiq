using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.General
{
    public class Feedback:BaseEntity
    {
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public string Title { get; set; } = string.Empty; // "App crashes on login"
        public string Message { get; set; } = string.Empty; // The full details


        // When you (the Admin) read this feedback in your dashboard, 
        // you switch this to 'true' so you don't read it again.
        public bool IsReviewed { get; set; } = false;
    }
}
