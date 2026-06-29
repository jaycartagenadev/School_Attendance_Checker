using SchoolAttendance.Application.Common.Behaviors;

namespace SchoolAttendance.Application.Features.Auth.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : ICommand;
