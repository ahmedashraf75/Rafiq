using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Auth
{
    public class ResendOtpRequestDto
    {
        [Required]
        public string Identifier { get; set; } = string.Empty;

        [Required]
        public OtpPurpose? Purpose { get; set; }
    }
}
