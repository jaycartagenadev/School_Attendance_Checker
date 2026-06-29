using MediatR;
using SchoolAttendance.Domain.Common.Abstractions;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Classes.Commands.DeleteClass;

public sealed class DeleteClassCommandHandler : IRequestHandler<DeleteClassCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteClassCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task Handle(DeleteClassCommand request, CancellationToken cancellationToken)
    {
        var @class = await _unitOfWork.Classes.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), request.Id);

        @class.SoftDelete(_currentUserService.UserId?.ToString() ?? "system");
    }
}
