using System;

namespace Rafiq.Application.DTOs.General
{
    public class DocumentResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? FileUrl { get; set; }
        public DateTime Date { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
    }
}
