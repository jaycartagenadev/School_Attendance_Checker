using SchoolAttendance.Domain.Common.Guards;
using SchoolAttendance.Domain.Common.Primitives;

namespace SchoolAttendance.Domain.Entities;

/// <summary>
/// Refresh token used for JWT token rotation. A user may have multiple active refresh tokens (multi-device).
/// </summary>
public sealed class RefreshToken : Entity
{
    private RefreshToken() { }

    private RefreshToken(
        Guid id,
        Guid userId,
        string token,
        DateTime expiresAt,
        string createdByIp) : base(id)
    {
        UserId = Guard.AgainstEmptyGuid(userId, nameof(userId));
        Token = Guard.AgainstNullOrWhiteSpace(token, nameof(token));
        ExpiresAt = expiresAt;
        CreatedByIp = createdByIp;
    }

    public Guid UserId { get; private set; }
    public string Token { get; private set; } = default!;
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public string? ReplacedByToken { get; private set; }
    public string CreatedByIp { get; private set; } = default!;
    public string? RevokedByIp { get; private set; }

    public User User { get; private set; } = default!;

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsRevoked && !IsExpired;

    public static RefreshToken Create(
        Guid userId,
        string token,
        DateTime expiresAt,
        string createdByIp) =>
        new(Guid.NewGuid(), userId, token, expiresAt, createdByIp);

    public void Revoke(string replacedByToken, string revokedByIp)
    {
        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
        ReplacedByToken = replacedByToken;
        RevokedByIp = revokedByIp;
    }
}
