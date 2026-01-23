using Rafiq.Domain.Entities.Common;
using Rafiq.Domain.Entities.General;
using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Domain.Entities.Users
{
    public class User : BaseEntity
    {
        public UserType Type { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; } 



        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; }

        public FatherProfile? FatherProfile { get; set; }
        public MotherProfile? MotherProfile { get; set; }
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
