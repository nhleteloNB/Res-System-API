using FluentValidation;
using ResAPI.DTOs;

namespace ResAPI.Validators
{
    public class TrackRequestDtoValidator : AbstractValidator<TrackRequestDTO>
    {
        public TrackRequestDtoValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage("Please select your unit.");

            RuleFor(x => x.AccessCode)
                .NotEmpty().WithMessage("Access code is required.")
                .MaximumLength(20);
        }
    }
}