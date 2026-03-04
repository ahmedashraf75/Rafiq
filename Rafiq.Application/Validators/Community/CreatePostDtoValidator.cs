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
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot be longer than 100 characters.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required.")
                .MaximumLength(2000).WithMessage("Content is too long.");

            RuleFor(x => x.TagId)
                .NotEmpty().WithMessage("You must select a tag.");
        }
    }
}
