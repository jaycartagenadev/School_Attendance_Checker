namespace SchoolAttendance.Domain.Common.Abstractions;

/// <summary>
/// Abstraction for date/time services. Enables deterministic time in tests.
/// </summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    DateOnly Today { get; }
}
