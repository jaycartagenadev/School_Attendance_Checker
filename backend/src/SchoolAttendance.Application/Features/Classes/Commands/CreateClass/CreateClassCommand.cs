using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Classes;

namespace SchoolAttendance.Application.Features.Classes.Commands.CreateClass;

public sealed record CreateClassCommand(
    string Name,
    string Code,
    Guid TeacherId,
    int AcademicYear,
    string Semester,
    string? Room = null,
    string? Schedule = null) : ICommand<ClassDto>;
