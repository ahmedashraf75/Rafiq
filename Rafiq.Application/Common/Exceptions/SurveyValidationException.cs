using Rafiq.Application.DTOs.Survey;
using System;

namespace Rafiq.Application.Common.Exceptions
{
    /// <summary>
    /// Exception thrown when survey validation fails (e.g., frequency rule violation)
    /// </summary>
    public class SurveyValidationException : Exception
    {
        public ValidationErrorDto ValidationError { get; }

        public SurveyValidationException(ValidationErrorDto validationError)
            : base(validationError.Message)
        {
            ValidationError = validationError;
        }

        public SurveyValidationException(string message) : base(message)
        {
            ValidationError = new ValidationErrorDto
            {
                ErrorCode = "VALIDATION_ERROR",
                Message = message
            };
        }
    }
}
