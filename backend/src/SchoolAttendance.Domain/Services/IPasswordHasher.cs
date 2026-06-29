namespace SchoolAttendance.Domain.Services;

/// <summary>Abstraction for password hashing to keep BCrypt out of the domain layer.</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
