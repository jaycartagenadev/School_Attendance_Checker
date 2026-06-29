using FluentValidation;

namespace SchoolAttendance.Application.Features.Classes.Commands.UpdateClass;

public sealed class UpdateClassCommandValidator : AbstractValidator<UpdateClassCommand>
{
    public UpdateClassCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Class id is required.");
        RuleFor(x => x.TeacherId).NotEmpty().WithMessage("Teacher id is required.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Class name is required.")
            .MaximumLength(200).WithMessage("Class name must not exceed 200 characters.");
    }
}
