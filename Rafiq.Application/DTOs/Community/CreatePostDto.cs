using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.DTOs.Community
{
    public class CreatePostDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public Guid TagId { get; set; }

        // The image is optional. We use the nullable ? symbol.
        public IFormFile? Image { get; set; }
    }
}
