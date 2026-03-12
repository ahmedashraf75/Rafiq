using System;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Medical
{
    public class CreateVaccinationDto
    {
        [Required]
        public Guid? ChildId { get; set; }
        
        [Required]
        public string VaccineName { get; set; } = string.Empty;
        
        [Required]
        public string AgeGroup { get; set; } = string.Empty; // "Birth", "2 Months", etc.

        public DateTime DueDate { get; set; } // General expected date
    }

    public class ScheduleVaccinationDto
    {
        [Required]
        public DateTime? ScheduledDate { get; set; }
    }

    public class VaccinationResponseDto
    {
        public Guid Id { get; set; }
        public Guid ChildId { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public DateTime? TakenDate { get; set; }
        public bool IsTaken { get; set; }
        public string? Notes { get; set; }
    }
}
