using FluentValidation;
using ResAPI.DTOs;

namespace ResAPI.Validators
{
    public class CreateAnnouncementDTOValidator : AbstractValidator<CreateAnnouncementDTO>
    {
        public CreateAnnouncementDTOValidator()
        {
            RuleFor(x => x.Category)
                .IsInEnum();

            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Body)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.CreatedByStaffId)
                .GreaterThan(0);
        }
    }

    public class UpdateAnnouncementDTOValidator : AbstractValidator<UpdateAnnouncementDTO>
    {
        public UpdateAnnouncementDTOValidator()
        {
            When(x => x.Category.HasValue, () =>
            {
                RuleFor(x => x.Category!.Value)
                    .IsInEnum();
            });
        
            When(x => x.Title != null, () =>
            {
                RuleFor(x => x.Title)
                    .NotEmpty()
                    .MaximumLength(100);
            });

            When(x => x.Body != null, () =>
            {
                RuleFor(x => x.Body)
                    .NotEmpty()
                    .MaximumLength(500);
            });
        }
    }
}