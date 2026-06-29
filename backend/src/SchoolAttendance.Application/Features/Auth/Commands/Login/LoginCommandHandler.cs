using MediatR;
using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Auth;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Domain.Services;
using RefreshTokenEntity = SchoolAttendance.Domain.Entities.RefreshToken;

namespace SchoolAttendance.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IClientIpService _clientIpService;

    public LoginCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IClientIpService clientIpService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _clientIpService = clientIpService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken)
            ?? throw new UnauthorizedException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedException("Your account has been deactivated.");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var (refreshTokenValue, expiresAt) = _jwtTokenService.GenerateRefreshToken();

        var refreshToken = RefreshTokenEntity.Create(
            user.Id,
            refreshTokenValue,
            expiresAt,
            _clientIpService.GetClientIp());

        _unitOfWork.RefreshTokens.Add(refreshToken);
        user.RecordLogin();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new LoginResponse(
            AccessToken: accessToken,
            RefreshToken: refreshTokenValue,
            ExpiresAt: expiresAt,
            User: new UserDto(
                user.Id,
                user.FullName,
                user.Email.Value,
                user.Role,
                user.IsActive,
                user.ProfilePhotoUrl,
                user.LastLoginAt,
                user.CreatedAt));
    }
}
