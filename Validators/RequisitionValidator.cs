using FluentValidation;
using TalentAcquisition.Api.Models;

namespace TalentAcquisition.Api.Validators;

public class RequisitionValidator : AbstractValidator<RequisitionFormData>
{
    public RequisitionValidator()
    {
        RuleFor(x => x.PositionTitle)
            .NotEmpty().WithMessage("Position Title is required")
            .MaximumLength(100).WithMessage("Position Title must not exceed 100 characters");

        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("Department is required");

        RuleFor(x => x.HiringManager)
            .NotEmpty().WithMessage("Hiring Manager is required");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required");

        RuleFor(x => x.RequiredSkills)
            .NotEmpty().WithMessage("At least one skill is required");

        RuleFor(x => x.Experience)
            .GreaterThanOrEqualTo(0).WithMessage("Experience cannot be negative")
            .LessThanOrEqualTo(30).WithMessage("Experience cannot exceed 30 years");

        RuleFor(x => x.Budget)
            .GreaterThan(0).WithMessage("Budget must be greater than 0");

        RuleFor(x => x.ContractDuration)
            .GreaterThan(0).WithMessage("Contract Duration must be greater than 0");

        RuleFor(x => x.NumberOfPositions)
            .GreaterThan(0).WithMessage("Number of Positions must be greater than 0");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("Priority is required");

        RuleFor(x => x.ExpectedJoiningDate)
            .NotEmpty().WithMessage("Expected Joining Date is required");
    }
}
