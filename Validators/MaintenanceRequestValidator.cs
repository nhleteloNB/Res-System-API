using FluentValidation;
using ResAPI.DTOs;
using ResAPI.Models;

namespace ResAPI.Validators
{
    public class CreateMaintenanceRequestValidator : AbstractValidator<CreateMaintenanceRequestDTO>
    {
        public CreateMaintenanceRequestValidator()
        {
            RuleFor(x => x.UnitId)
                .GreaterThan(0)
                .WithMessage("A valid unit is required.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0)
                .WithMessage("A valid maintenance category is required.");

            RuleFor(x => x.ProblemDescription)
                .NotEmpty()
                .WithMessage("Problem description is required.")
                .MaximumLength(500)
                .WithMessage("Problem description cannot exceed 500 characters.");
        }
    }

    public class UpdateMaintenanceRequestValidator : AbstractValidator<UpdateMaintenanceRequestDTO>
    {
        public UpdateMaintenanceRequestValidator()
        {
            RuleFor(x => x.AssignedTechnicianId)
                .GreaterThan(0)
                .When(x => x.AssignedTechnicianId.HasValue)
                .WithMessage("Invalid technician id.");

            RuleFor(x => x.CompletionNotes)
                .MaximumLength(500)
                .When(x => !string.IsNullOrWhiteSpace(x.CompletionNotes));

            RuleFor(x => x.CompletionNotes)
                .NotEmpty()
                .When(x => x.Status == MaintenanceStatus.Completed)
                .WithMessage("Completion notes are required when completing a request.");
        }
    }
}