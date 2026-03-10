using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Community
{
    public class CreateExperienceDto
    {
        [Required]
        public string Challenge { get; set; } = string.Empty;

        [Required]
        public string Solution { get; set; } = string.Empty;
    }
}
