namespace SchoolAttendance.Domain.Common.Abstractions;

/// <summary>
/// Abstraction for accessing the currently authenticated user's identity in domain/application layers.
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}
