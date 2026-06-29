using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Domain.Services;

/// <summary>Abstraction for JWT token generation and refresh token creation.</summary>
public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    (string Token, DateTime ExpiresAt) GenerateRefreshToken();
}
