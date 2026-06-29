using MediatR;

namespace SchoolAttendance.Domain.Common.Primitives;

/// <summary>
/// Marker interface for all domain events. Domain events are processed after the transaction commits.
/// </summary>
public interface IDomainEvent : INotification
{
    Guid EventId { get; }
    DateTime OccurredAt { get; }
}
