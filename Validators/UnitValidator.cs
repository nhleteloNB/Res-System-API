using FluentValidation;
using ResAPI.DTOs;

namespace ResAPI.Validators
{
    public class CreateUnitDtoValidator : AbstractValidator<CreateUnitDTO>
    {
        public CreateUnitDtoValidator()
        {
            RuleFor(x => x.UnitNumber)
                .NotEmpty().WithMessage("Unit number is required.")
                .MaximumLength(25);

            RuleFor(x => x.FloorLevel)
                .NotEmpty().WithMessage("Floor level is required.")
                .MaximumLength(25);
        }
    }

    public class UpdateUnitDtoValidator : AbstractValidator<UpdateUnitDTO>
    {
        public UpdateUnitDtoValidator()
        {
            RuleFor(x => x.UnitNumber)
                .NotEmpty().WithMessage("Unit number cannot be blank if provided.")
                .MaximumLength(25)
                .When(x => x.UnitNumber is not null);

            RuleFor(x => x.FloorLevel)
                .NotEmpty().WithMessage("Floor level cannot be blank if provided.")
                .MaximumLength(25)
                .When(x => x.FloorLevel is not null);
        }
    }
}