using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Teachers;

namespace SchoolAttendance.Application.Features.Teachers.Commands.CreateTeacher;

public sealed record CreateTeacherCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string EmployeeNumber,
    string Department,
    DateOnly HireDate,
    string? Specialization = null,
    Guid? UserId = null) : ICommand<TeacherDto>;
