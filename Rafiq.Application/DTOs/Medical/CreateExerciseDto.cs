using Microsoft.AspNetCore.Http;
using Rafiq.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Medical
{
    public class CreateExerciseDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string ShortSummary { get; set; } = string.Empty;

        [Required]
        public string FullDescription { get; set; } = string.Empty;

        [Required]
        public Trimester TargetTrimester { get; set; }

        public IFormFile? Image { get; set; }
    }
}
