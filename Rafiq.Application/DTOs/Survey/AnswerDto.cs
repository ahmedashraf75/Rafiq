using System;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Survey
{
    /// <summary>
    /// Represents a single answer to a question
    /// </summary>
    public class AnswerDto
    {
        [Required]
        public Guid QuestionId { get; set; }
        
        [Required]
        [Range(0, 3)]
        public int SelectedIndex { get; set; }
    }
}
