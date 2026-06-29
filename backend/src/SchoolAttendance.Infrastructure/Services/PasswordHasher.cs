using SchoolAttendance.Domain.Services;

namespace SchoolAttendance.Infrastructure.Services;

/// <summary>
/// BCrypt password hasher implementation. Work factor 12 provides a good security/performance balance.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string hash) =>
        BCrypt.Net.BCrypt.Verify(password, hash);
}
