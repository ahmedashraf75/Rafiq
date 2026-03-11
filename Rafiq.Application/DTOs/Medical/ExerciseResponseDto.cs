using Rafiq.Domain.Enums;
using System;

namespace Rafiq.Application.DTOs.Medical
{
    public class ExerciseResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortSummary { get; set; } = string.Empty;
        public string FullDescription { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public Trimester TargetTrimester { get; set; }
    }
}
