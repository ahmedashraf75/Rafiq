using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rafiq.Application.DTOs.Survey
{
    /// <summary>
    /// Request DTO for submitting survey answers
    /// </summary>
    public class SubmitSurveyRequestDto
    {
        [Required]
        public Guid SurveyDefinitionId { get; set; }
        
        [Required]
        public Guid MotherProfileId { get; set; }
        
        [Required]
        public DateTime TakenDate { get; set; }
        
        [Required]
        [MinLength(10)]
        [MaxLength(10)]
        public List<AnswerDto> Answers { get; set; } = new List<AnswerDto>();
    }
}
