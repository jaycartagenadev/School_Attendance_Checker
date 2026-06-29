using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Students;

namespace SchoolAttendance.Application.Features.Students.Queries.GetStudentById;

public sealed record GetStudentByIdQuery(Guid Id) : IQuery<StudentDto>;
