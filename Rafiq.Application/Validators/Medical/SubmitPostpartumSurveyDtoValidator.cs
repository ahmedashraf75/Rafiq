using FluentValidation;
using FluentValidation.Validators;
using Rafiq.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;


namespace Rafiq.Application.Validators.Medical
{
    public class SubmitPostpartumSurveyDtoValidator: AbstractValidator<SubmitSurveyDto>
    {
        public SubmitPostpartumSurveyDtoValidator()
        {
            RuleFor(x => x.Answers)
            .NotNull()
            .Must(a => a.Count == 10)
            .WithMessage("Survey must contain exactly 10 answers.");

            RuleForEach(x => x.Answers)
                .InclusiveBetween(0, 3)
                .WithMessage("Each answer must be between 0 and 3.");
        }
    }
}
