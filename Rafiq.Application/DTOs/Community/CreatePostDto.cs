using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.DTOs.Community
{
    public class CreatePostDto
    {
        // The title is not strictly needed for standard posts per UI
        public string? Title { get; set; }

        // Mapped to "Add Caption"
        public string? Content { get; set; }

        // Optional Tag
        public Guid? TagId { get; set; }

        // The image is optional. We use the nullable ? symbol.
        public IFormFile? Image { get; set; }
    }
}
