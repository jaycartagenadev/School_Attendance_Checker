using SchoolAttendance.Domain.Common.Abstractions;

namespace SchoolAttendance.Infrastructure.Services;

/// <summary>
/// System clock wrapper. Inject this instead of DateTime.UtcNow directly to enable
/// deterministic testing via a mocked implementation.
/// </summary>
public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);
}
