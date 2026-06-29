using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Attendance;

namespace SchoolAttendance.Application.Features.Attendance.Queries.GetAttendanceByStudent;

public sealed record GetAttendanceByStudentQuery(
    Guid StudentId,
    DateOnly? From = null,
    DateOnly? To = null,
    int Page = 1,
    int PageSize = 20) : IQuery<PagedResult<AttendanceDto>>;
