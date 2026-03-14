using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Auth
{
    public class VerifyRegistrationOtpDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string OtpCode { get; set; } = string.Empty;
    }
}
