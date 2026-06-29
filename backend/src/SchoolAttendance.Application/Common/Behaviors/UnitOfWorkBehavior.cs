using MediatR;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior that wraps command handlers in a unit of work transaction.
/// Automatically commits on success and rolls back on exception.
/// Only applies to commands (ICommand marker), not queries.
/// </summary>
public sealed class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UnitOfWorkBehavior(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ICommand<TResponse> and not ICommand)
            return await next();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var response = await next();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return response;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

/// <summary>Marker interface for CQRS commands that produce a result.</summary>
public interface ICommand<out TResponse> : IRequest<TResponse> { }

/// <summary>Marker interface for CQRS commands that produce no result.</summary>
public interface ICommand : IRequest { }

/// <summary>Marker interface for CQRS queries.</summary>
public interface IQuery<out TResponse> : IRequest<TResponse> { }
