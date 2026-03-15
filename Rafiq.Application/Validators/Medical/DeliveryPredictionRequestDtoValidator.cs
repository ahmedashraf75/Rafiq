using FluentValidation;
using Rafiq.Application.DTOs;
using System;

namespace Rafiq.Application.Validators.Medical
{
    public class DeliveryPredictionRequestDtoValidator : AbstractValidator<DeliveryPredictionRequestDto>
    {
        private const int ExpectedFeatureCount = 12;

        public DeliveryPredictionRequestDtoValidator()
        {
            RuleFor(x => x.Features)
                .NotNull()
                .WithMessage("Features array is required.")
                .Must(features => features.Count == ExpectedFeatureCount)
                .WithMessage($"Features must contain exactly {ExpectedFeatureCount} numeric values.");

            RuleForEach(x => x.Features)
                .Must(IsFiniteNumber)
                .WithMessage("Each feature must be a valid finite number.");
        }

        private static bool IsFiniteNumber(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
