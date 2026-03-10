using Microsoft.AspNetCore.Identity;
using Rafiq.Domain.Entities.General;
using System;
using System.Collections.Generic;

namespace Rafiq.Domain.Entities.Users
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; } 

        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public FatherProfile? FatherProfile { get; set; }
        public MotherProfile? MotherProfile { get; set; }
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
