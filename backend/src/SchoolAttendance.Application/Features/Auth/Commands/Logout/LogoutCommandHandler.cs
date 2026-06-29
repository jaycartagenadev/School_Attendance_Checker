using MediatR;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Domain.Services;

namespace SchoolAttendance.Application.Features.Auth.Commands.Logout;

public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClientIpService _clientIpService;

    public LogoutCommandHandler(IUnitOfWork unitOfWork, IClientIpService clientIpService)
    {
        _unitOfWork = unitOfWork;
        _clientIpService = clientIpService;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await _unitOfWork.RefreshTokens.GetActiveTokenAsync(request.RefreshToken, cancellationToken);
        if (token is null) return; // idempotent

        token.Revoke(string.Empty, _clientIpService.GetClientIp());
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
