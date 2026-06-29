using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Contracts.Auth;

public sealed record UserDto(
    Guid Id,
    string FullName,
    string Email,
    UserRole Role,
    bool IsActive,
    string? ProfilePhotoUrl,
    DateTime? LastLoginAt,
    DateTime CreatedAt);
