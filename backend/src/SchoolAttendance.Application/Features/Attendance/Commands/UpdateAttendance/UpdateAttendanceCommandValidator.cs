using FluentValidation;

namespace SchoolAttendance.Application.Features.Attendance.Commands.UpdateAttendance;

public sealed class UpdateAttendanceCommandValidator : AbstractValidator<UpdateAttendanceCommand>
{
    public UpdateAttendanceCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Attendance id is required.");
    }
}
