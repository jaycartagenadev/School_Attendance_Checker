using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Contracts.Students;

public sealed record StudentDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string Email,
    string StudentNumber,
    DateOnly DateOfBirth,
    Gender Gender,
    int? GradeLevel,
    string? Section,
    string? Address,
    string? GuardianName,
    string? GuardianContact,
    string? ProfilePhotoUrl,
    DateTime CreatedAt);

public sealed record CreateStudentRequest(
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
    string? GuardianContact = null);

public sealed record UpdateStudentRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    DateOnly DateOfBirth,
    Gender Gender,
    int? GradeLevel,
    string? Section,
    string? Address,
    string? GuardianName,
    string? GuardianContact);

public sealed record StudentListRequest(
    int Page = 1,
    int PageSize = 20,
    string? Search = null);
