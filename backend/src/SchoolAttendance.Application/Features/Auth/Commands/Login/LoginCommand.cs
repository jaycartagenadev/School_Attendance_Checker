using MediatR;
using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Auth;

namespace SchoolAttendance.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<LoginResponse>;
