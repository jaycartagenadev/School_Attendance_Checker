using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Classes;

namespace SchoolAttendance.Application.Features.Classes.Queries.GetClasses;

public sealed record GetClassesQuery(int Page = 1, int PageSize = 20, string? Search = null)
    : IQuery<PagedResult<ClassDto>>;
