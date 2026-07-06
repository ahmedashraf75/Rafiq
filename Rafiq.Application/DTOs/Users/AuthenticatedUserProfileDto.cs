using Rafiq.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Rafiq.Application.DTOs.Users
{
    public class AuthenticatedUserProfileDto
    {
        public AuthenticatedUserBasicInfoDto User { get; set; } = new();
        public AuthenticatedMotherProfileDto? MotherProfile { get; set; }
        public AuthenticatedFatherProfileDto? FatherProfile { get; set; }
    }

    public class AuthenticatedUserBasicInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public bool IsEmailVerified { get; set; }
        public string? ProfileImageUrl { get; set; }
    }

    public class AuthenticatedMotherProfileDto
    {
        public Guid Id { get; set; }
        public bool IsPregnant { get; set; }
        public DateTime? PregnancyDueDate { get; set; }
        public int? CurrentPregnancyWeek { get; set; }
        public int? CurrentPregnancyMonth { get; set; }
        public string? Bio { get; set; }
        public List<AuthenticatedChildProfileDto> Children { get; set; } = new();
    }

    public class AuthenticatedFatherProfileDto
    {
        public Guid Id { get; set; }
        public string PartnerEmail { get; set; } = string.Empty;
        public bool IsConnectionApproved { get; set; }
        public AuthenticatedLinkedMotherProfileDto? LinkedMotherProfile { get; set; }
    }

    public class AuthenticatedLinkedMotherProfileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsPregnant { get; set; }
        public DateTime? PregnancyDueDate { get; set; }
        public int? CurrentPregnancyWeek { get; set; }
        public int? CurrentPregnancyMonth { get; set; }
        public List<AuthenticatedChildProfileDto> Children { get; set; } = new();
    }

    public class AuthenticatedChildProfileDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Nickname { get; set; }
        public ChildGender Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public double? Height { get; set; }
        public double? Weight { get; set; }
        public string? BloodType { get; set; }
    }
}
