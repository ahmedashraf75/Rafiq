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

        // Allowed values: "MotherProfile" or "FatherProfile".
        // Legacy values like "Mother Profile" / "Father Profile" are still accepted in AuthService normalization.
        public string ProfileType { get; set; } = string.Empty;

        // Legacy client field (deprecated). Kept for backward compatibility only.
        public string Role { get; set; } = string.Empty;

        public int? CurrentPregnancyWeek { get; set; } // Only relevant for MotherProfile
    }
}
