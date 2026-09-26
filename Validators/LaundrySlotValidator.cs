using FluentValidation;
using ResAPI.DTOs;
using ResAPI.Models;

namespace ResAPI.Validators
{
    public class CreateLaundrySlotValidator : AbstractValidator<CreateLaundrySlotDTO>
    {
        public CreateLaundrySlotValidator()
        {
            RuleFor(x => x.WasherNumber)
                .GreaterThan(0)
                .WithMessage("Washer number must be greater than zero.");
        }
    }

    public class UpdateLaundrySlotValidator : AbstractValidator<UpdateLaundrySlotDTO>
    {
        public UpdateLaundrySlotValidator()
        {
            RuleFor(x => x.WasherNumber)
                .GreaterThan(0)
                .When(x => x.WasherNumber.HasValue)
                .WithMessage("Washer number must be greater than zero.");
        }
    }
}