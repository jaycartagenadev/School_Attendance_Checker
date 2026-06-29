using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Attendance;

namespace SchoolAttendance.Application.Features.Attendance.Queries.GetAttendanceByClass;

public sealed record GetAttendanceByClassQuery(Guid ClassId, DateOnly Date, int Page = 1, int PageSize = 20)
    : IQuery<PagedResult<AttendanceDto>>;
