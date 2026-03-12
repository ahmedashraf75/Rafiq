using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Auth
{
    public class ForgetPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
