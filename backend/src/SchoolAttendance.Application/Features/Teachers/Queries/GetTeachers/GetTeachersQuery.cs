using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Teachers;

namespace SchoolAttendance.Application.Features.Teachers.Queries.GetTeachers;

public sealed record GetTeachersQuery(int Page = 1, int PageSize = 20, string? Search = null)
    : IQuery<PagedResult<TeacherDto>>;
