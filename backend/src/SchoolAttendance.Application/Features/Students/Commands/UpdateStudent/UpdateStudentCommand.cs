using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Students;
using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Features.Students.Commands.UpdateStudent;

public sealed record UpdateStudentCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string? MiddleName,
    DateOnly DateOfBirth,
    Gender Gender,
    int? GradeLevel,
    string? Section,
    string? Address,
    string? GuardianName,
    string? GuardianContact) : ICommand<StudentDto>;
