using MediatR;
using SchoolAttendance.Application.Contracts.Auth;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Domain.Services;
using RefreshTokenEntity = SchoolAttendance.Domain.Entities.RefreshToken;

namespace SchoolAttendance.Application.Features.Auth.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IClientIpService _clientIpService;

    public RefreshTokenCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService,
        IClientIpService clientIpService)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _clientIpService = clientIpService;
    }

    public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var existingToken = await _unitOfWork.RefreshTokens.GetActiveTokenAsync(request.Token, cancellationToken)
            ?? throw new UnauthorizedException("Invalid or expired refresh token.");

        var user = await _unitOfWork.Users.GetByIdAsync(existingToken.UserId, cancellationToken)
            ?? throw new UnauthorizedException("User not found.");

        if (!user.IsActive)
            throw new UnauthorizedException("Your account has been deactivated.");

        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var (newRefreshTokenValue, expiresAt) = _jwtTokenService.GenerateRefreshToken();

        existingToken.Revoke(newRefreshTokenValue, _clientIpService.GetClientIp());

        var newRefreshToken = RefreshTokenEntity.Create(
            user.Id,
            newRefreshTokenValue,
            expiresAt,
            _clientIpService.GetClientIp());

        _unitOfWork.RefreshTokens.Add(newRefreshToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RefreshTokenResponse(accessToken, newRefreshTokenValue, expiresAt);
    }
}
