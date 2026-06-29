using FluentValidation;

namespace SchoolAttendance.Application.Features.Classes.Commands.EnrollStudent;

public sealed class EnrollStudentCommandValidator : AbstractValidator<EnrollStudentCommand>
{
    public EnrollStudentCommandValidator()
    {
        RuleFor(x => x.ClassId).NotEmpty().WithMessage("Class id is required.");
        RuleFor(x => x.StudentId).NotEmpty().WithMessage("Student id is required.");
    }
}
