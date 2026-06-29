namespace SchoolAttendance.Domain.Common.Primitives;

/// <summary>
/// Base record for domain events providing a default EventId and OccurredAt timestamp.
/// </summary>
public abstract record DomainEvent(Guid EventId, DateTime OccurredAt) : IDomainEvent
{
    protected DomainEvent() : this(Guid.NewGuid(), DateTime.UtcNow) { }
}
