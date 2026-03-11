using Microsoft.AspNetCore.Http;
using System;

namespace Rafiq.Application.DTOs.General
{
    public class CreateMemoryDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public IFormFile? Image { get; set; }
    }
}
