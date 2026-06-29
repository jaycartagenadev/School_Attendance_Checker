using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Teachers;

namespace SchoolAttendance.Application.Features.Teachers.Commands.UpdateTeacher;

public sealed record UpdateTeacherCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string Department,
    string? Specialization) : ICommand<TeacherDto>;
