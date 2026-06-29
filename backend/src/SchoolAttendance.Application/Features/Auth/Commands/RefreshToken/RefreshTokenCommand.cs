using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Auth;

namespace SchoolAttendance.Application.Features.Auth.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string Token) : ICommand<RefreshTokenResponse>;
