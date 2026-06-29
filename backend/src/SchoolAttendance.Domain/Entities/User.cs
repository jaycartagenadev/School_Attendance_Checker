using SchoolAttendance.Domain.Common.Guards;
using SchoolAttendance.Domain.Common.Primitives;
using SchoolAttendance.Domain.Enums;
using SchoolAttendance.Domain.ValueObjects;

namespace SchoolAttendance.Domain.Entities;

/// <summary>
/// Represents a system user (teacher, student, or administrator).
/// </summary>
public sealed class User : Entity
{
    private User() { }

    private User(
        Guid id,
        string firstName,
        string lastName,
        Email email,
        string passwordHash,
        UserRole role) : base(id)
    {
        FirstName = Guard.AgainstNullOrWhiteSpace(firstName, nameof(firstName));
        LastName = Guard.AgainstNullOrWhiteSpace(lastName, nameof(lastName));
        Email = Guard.AgainstNull(email, nameof(email));
        PasswordHash = Guard.AgainstNullOrWhiteSpace(passwordHash, nameof(passwordHash));
        Role = role;
        IsActive = true;
    }

    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public Email Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public string? ProfilePhotoUrl { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];

    public static User Create(
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        UserRole role) =>
        new(Guid.NewGuid(), firstName, lastName, Email.Create(email), passwordHash, role);

    public void UpdateProfile(string firstName, string lastName)
    {
        FirstName = Guard.AgainstNullOrWhiteSpace(firstName, nameof(firstName));
        LastName = Guard.AgainstNullOrWhiteSpace(lastName, nameof(lastName));
    }

    public void SetProfilePhoto(string url) =>
        ProfilePhotoUrl = Guard.AgainstNullOrWhiteSpace(url, nameof(url));

    public void RecordLogin() => LastLoginAt = DateTime.UtcNow;

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;

    public void ChangePassword(string newPasswordHash) =>
        PasswordHash = Guard.AgainstNullOrWhiteSpace(newPasswordHash, nameof(newPasswordHash));
}
