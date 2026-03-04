using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.DTOs
{
    public class SubmitSurveyDto
    {        
        public List<int> Answers { get; set; } = new List<int>();
    }
}
