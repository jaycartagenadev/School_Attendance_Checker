using FluentValidation;

namespace SchoolAttendance.Application.Features.Classes.Commands.CreateClass;

public sealed class CreateClassCommandValidator : AbstractValidator<CreateClassCommand>
{
    public CreateClassCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Class name is required.")
            .MaximumLength(200).WithMessage("Class name must not exceed 200 characters.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Class code is required.")
            .MaximumLength(50).WithMessage("Class code must not exceed 50 characters.");

        RuleFor(x => x.TeacherId).NotEmpty().WithMessage("Teacher id is required.");
        RuleFor(x => x.Semester).NotEmpty().WithMessage("Semester is required.");
        RuleFor(x => x.Room).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Room));
        RuleFor(x => x.Schedule).MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.Schedule));
    }
}
