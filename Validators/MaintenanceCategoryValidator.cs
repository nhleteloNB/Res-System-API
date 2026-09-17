using FluentValidation;
using ResAPI.DTOs;

namespace ResAPI.Validators
{
    public class CreateMaintenanceCategoryDtoValidator : AbstractValidator<CreateMaintenanceCategoryDTO>
    {
        public CreateMaintenanceCategoryDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required.")
                .MaximumLength(50);
        }
    }

    public class UpdateMaintenanceCategoryDtoValidator : AbstractValidator<UpdateMaintenanceCategoryDTO>
    {
        public UpdateMaintenanceCategoryDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name cannot be blank if provided.")
                .MaximumLength(50)
                .When(x => x.Name is not null);
        }
    }
}