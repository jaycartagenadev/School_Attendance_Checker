using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Teachers;

namespace SchoolAttendance.Application.Features.Teachers.Queries.GetTeacherById;

public sealed record GetTeacherByIdQuery(Guid Id) : IQuery<TeacherDto>;
