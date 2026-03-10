using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.DTOs.Auth
{
    public class RegisterRequestDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        
        public string Role { get; set; } = string.Empty; // "Mother Profile" or "Father Profile"
        public int? CurrentPregnancyWeek { get; set; } // Only required if Role is "Mother Profile"
    }
}
