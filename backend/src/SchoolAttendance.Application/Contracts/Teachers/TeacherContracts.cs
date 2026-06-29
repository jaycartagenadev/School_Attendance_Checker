namespace SchoolAttendance.Application.Contracts.Teachers;

public sealed record TeacherDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string Email,
    string EmployeeNumber,
    string Department,
    DateOnly HireDate,
    string? Specialization,
    string? ProfilePhotoUrl,
    DateTime CreatedAt);

public sealed record CreateTeacherRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string EmployeeNumber,
    string Department,
    DateOnly HireDate,
    string? Specialization = null,
    Guid? UserId = null);

public sealed record UpdateTeacherRequest(
    string FirstName,
    string LastName,
    string Department,
    string? Specialization);
