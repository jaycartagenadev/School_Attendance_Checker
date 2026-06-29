using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Students;

namespace SchoolAttendance.Application.Features.Students.Queries.GetStudents;

public sealed record GetStudentsQuery(int Page = 1, int PageSize = 20, string? Search = null)
    : IQuery<PagedResult<StudentDto>>;
