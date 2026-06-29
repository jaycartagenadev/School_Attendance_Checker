using SchoolAttendance.Application.Contracts.Students;

namespace SchoolAttendance.Application.Contracts.Classes;

public sealed record ClassDto(
    Guid Id,
    string Name,
    string Code,
    Guid TeacherId,
    string TeacherName,
    int AcademicYear,
    string Semester,
    string? Room,
    string? Schedule,
    int StudentCount,
    DateTime CreatedAt);

public sealed record ClassDetailDto(
    Guid Id,
    string Name,
    string Code,
    Guid TeacherId,
    string TeacherName,
    int AcademicYear,
    string Semester,
    string? Room,
    string? Schedule,
    IReadOnlyList<StudentDto> Students,
    DateTime CreatedAt);

public sealed record CreateClassRequest(
    string Name,
    string Code,
    Guid TeacherId,
    int AcademicYear,
    string Semester,
    string? Room = null,
    string? Schedule = null);

public sealed record UpdateClassRequest(
    string Name,
    Guid TeacherId,
    string? Room,
    string? Schedule);

public sealed record EnrollStudentRequest(Guid StudentId);
