using FluentValidation;
using Rafiq.Application.DTOs.Survey;

namespace Rafiq.Application.Validators
{
    /// <summary>
    /// Validation rules for EPDS survey submission requests
    /// </summary>
    public class SubmitSurveyRequestDtoValidator : AbstractValidator<SubmitSurveyRequestDto>
    {
        public SubmitSurveyRequestDtoValidator()
        {
            // Survey Definition ID validation
            RuleFor(x => x.SurveyDefinitionId)
                .NotEmpty()
                .WithMessage("Survey definition ID is required");

            // Mother Profile ID validation
            RuleFor(x => x.MotherProfileId)
                .NotEmpty()
                .WithMessage("Mother profile ID is required");

            // TakenDate validation (only check not future, no 3-month constraint)
            RuleFor(x => x.TakenDate)
                .NotEmpty()
                .WithMessage("Taken date is required")
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("Taken date cannot be in the future");

            // Answers collection validation
            RuleFor(x => x.Answers)
                .NotNull()
                .WithMessage("Answers are required")
                .Must(answers => answers != null && answers.Count == 10)
                .WithMessage("Exactly 10 answers are required for EPDS survey");

            // Individual answer validation
            RuleForEach(x => x.Answers)
                .SetValidator(new AnswerDtoValidator());
        }
    }

    /// <summary>
    /// Validation rules for individual answers
    /// </summary>
    public class AnswerDtoValidator : AbstractValidator<AnswerDto>
    {
        public AnswerDtoValidator()
        {
            // Question ID validation
            RuleFor(x => x.QuestionId)
                .NotEmpty()
                .WithMessage("Question ID is required");

            // Selected index range validation
            RuleFor(x => x.SelectedIndex)
                .InclusiveBetween(0, 3)
                .WithMessage("Selected index must be between 0 and 3");
        }
    }
}
