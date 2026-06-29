using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Features.Attendance.Commands.BulkMarkAttendance;

public sealed record BulkMarkAttendanceCommand(
    Guid ClassId,
    DateOnly Date,
    IReadOnlyList<BulkAttendanceItem> Items) : ICommand<IReadOnlyList<AttendanceDto>>
{
    public sealed record BulkAttendanceItem(Guid StudentId, AttendanceStatus Status, string? Remarks = null);
}
