using FluentValidation;
using ResAPI.DTOs;

namespace ResAPI.Validators
{
    public class CreateInformationDTOValidator : AbstractValidator<CreateInformationDTO>
    {
        public CreateInformationDTOValidator()
        {
            RuleFor(x => x.Section)
                .IsInEnum();

            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Content)
                .NotEmpty()
                .MaximumLength(1000);
        }
    }

    public class UpdateInformationDTOValidator : AbstractValidator<UpdateInformationDTO>
    {
        public UpdateInformationDTOValidator()
        {
            When(x => x.Section.HasValue, () =>
            {
                RuleFor(x => x.Section!.Value)
                    .IsInEnum();
            });

            When(x => x.Title != null, () =>
            {
                RuleFor(x => x.Title)
                    .NotEmpty()
                    .MaximumLength(100);
            });

            When(x => x.Content != null, () =>
            {
                RuleFor(x => x.Content)
                    .NotEmpty()
                    .MaximumLength(1000);
            });
        }
    }
}