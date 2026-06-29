using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Classes;

namespace SchoolAttendance.Application.Features.Classes.Queries.GetClassById;

public sealed record GetClassByIdQuery(Guid Id) : IQuery<ClassDetailDto>;
