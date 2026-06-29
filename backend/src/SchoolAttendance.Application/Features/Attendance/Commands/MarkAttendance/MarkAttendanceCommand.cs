using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Features.Attendance.Commands.MarkAttendance;

public sealed record MarkAttendanceCommand(
    Guid ClassId,
    Guid StudentId,
    DateOnly Date,
    AttendanceStatus Status,
    string? Remarks = null) : ICommand<AttendanceDto>;
