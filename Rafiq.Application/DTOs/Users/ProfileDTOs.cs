using Rafiq.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Users
{
    public class LinkFatherDto
    {
        [Required]
        [EmailAddress]
        public string FatherEmail { get; set; } = string.Empty;
    }

    public class CreateBabyProfileDto
    {
        [Required]
        public string Nickname { get; set; } = string.Empty;

        [Required]
        public DateTime? DateOfBirth { get; set; }

        public double? Height { get; set; }
        public double? Weight { get; set; }
        
        [Required]
        public ChildGender? Gender { get; set; }
    }

    public class BabyProfileResponseDto
    {
        public Guid Id { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public double? Height { get; set; }
        public double? Weight { get; set; }
        public ChildGender Gender { get; set; }
    }
}
