using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Features.Attendance.Commands.UpdateAttendance;

public sealed record UpdateAttendanceCommand(Guid Id, AttendanceStatus Status, string? Remarks) : ICommand<AttendanceDto>;
