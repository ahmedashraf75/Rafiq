using FluentValidation;
using Rafiq.Application.DTOs.Community;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rafiq.Application.Validators.Community
{
    public class CreatePostDtoValidator: AbstractValidator<CreatePostDto>
    {
        public CreatePostDtoValidator()
        {
            RuleFor(x => x.Title)
                .MaximumLength(100).WithMessage("Title cannot be longer than 100 characters.")
                .When(x => !string.IsNullOrEmpty(x.Title));

            RuleFor(x => x.Content)
                .MaximumLength(2000).WithMessage("Content is too long.")
                .When(x => !string.IsNullOrEmpty(x.Content));
        }
    }
}
