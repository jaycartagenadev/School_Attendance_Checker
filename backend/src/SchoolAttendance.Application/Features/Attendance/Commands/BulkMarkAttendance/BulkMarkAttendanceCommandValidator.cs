using FluentValidation;

namespace SchoolAttendance.Application.Features.Attendance.Commands.BulkMarkAttendance;

public sealed class BulkMarkAttendanceCommandValidator : AbstractValidator<BulkMarkAttendanceCommand>
{
    public BulkMarkAttendanceCommandValidator()
    {
        RuleFor(x => x.ClassId).NotEmpty().WithMessage("Class id is required.");
        RuleFor(x => x.Date).NotEqual(default(DateOnly)).WithMessage("Attendance date is required.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("At least one attendance item is required.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.StudentId).NotEmpty().WithMessage("Student id is required.");
        });
    }
}
