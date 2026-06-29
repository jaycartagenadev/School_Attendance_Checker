using FluentValidation;

namespace SchoolAttendance.Application.Features.Attendance.Commands.MarkAttendance;

public sealed class MarkAttendanceCommandValidator : AbstractValidator<MarkAttendanceCommand>
{
    public MarkAttendanceCommandValidator()
    {
        RuleFor(x => x.ClassId).NotEmpty().WithMessage("Class id is required.");
        RuleFor(x => x.StudentId).NotEmpty().WithMessage("Student id is required.");
        RuleFor(x => x.Date).NotEqual(default(DateOnly)).WithMessage("Attendance date is required.");
    }
}
