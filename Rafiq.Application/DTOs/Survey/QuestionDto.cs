using System;
using System.Collections.Generic;

namespace Rafiq.Application.DTOs.Survey
{
    /// <summary>
    /// Represents a single question with localized options
    /// </summary>
    public class QuestionDto
    {
        public Guid Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public int QuestionOrder { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public bool IsCritical { get; set; }
    }
}
