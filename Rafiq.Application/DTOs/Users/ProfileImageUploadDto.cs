using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Users
{
    public class ProfileImageUploadDto
    {
        [Required]
        public IFormFile Image { get; set; } = null!;
    }
}
