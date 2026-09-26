using FluentValidation;
using ResAPI.DTOs;
using ResAPI.Models;

namespace ResAPI.Validators
{
    public class CreateLaundryRequestValidator : AbstractValidator<CreateLaundryRequestDTO>
    {
        public CreateLaundryRequestValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0)
                .WithMessage("A valid unit is required.");
        }
    }

    public class UpdateLaundryRequestValidator : AbstractValidator<UpdateLaundryRequestDTO>
    {
        public UpdateLaundryRequestValidator()
        {
            RuleFor(x => x.AssignedWasherId)
                .GreaterThan(0)
                .When(x => x.AssignedWasherId.HasValue)
                .WithMessage("Invalid washer id.");

            RuleFor(x => x.SlotId)
                .GreaterThan(0)
                .When(x => x.SlotId.HasValue)
                .WithMessage("Invalid laundry slot id.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage("Invalid laundry request status.");

            RuleFor(x => x.Status)
                .Must(status => status != LaundryStatus.Received)
                .When(x => x.Status.HasValue)
                .WithMessage("Cannot manually revert a laundry request to Received status.");
        }
    }

}