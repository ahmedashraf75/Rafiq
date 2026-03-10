using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Community
{
    public class CreateCommentDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;

        // Populate this only if replying to an existing comment
        public Guid? ParentCommentId { get; set; }
    }
}
