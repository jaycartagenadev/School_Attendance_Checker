using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Contracts.Auth;

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User);

public sealed record RefreshTokenRequest(string RefreshToken);
public sealed record RefreshTokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public sealed record LogoutRequest(string RefreshToken);
