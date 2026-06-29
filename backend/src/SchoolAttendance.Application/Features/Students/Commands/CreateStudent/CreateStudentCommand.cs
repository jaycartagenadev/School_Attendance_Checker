using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Students;
using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Features.Students.Commands.CreateStudent;

public sealed record CreateStudentCommand(
    string FirstName,
    string LastName,
    string? MiddleName,
    string Email,
    string Password,
    string StudentNumber,
    DateOnly DateOfBirth,
    Gender Gender,
    int? GradeLevel = null,
    string? Section = null,
    string? Address = null,
    string? GuardianName = null,
    string? GuardianContact = null) : ICommand<StudentDto>;
