using Microsoft.AspNetCore.Http;
using System;

namespace Rafiq.Application.DTOs.General
{
    public class CreateDocumentDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public IFormFile? File { get; set; }
    }
}
