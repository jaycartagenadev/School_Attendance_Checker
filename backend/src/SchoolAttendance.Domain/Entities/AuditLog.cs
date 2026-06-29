using SchoolAttendance.Domain.Common.Guards;
using SchoolAttendance.Domain.Common.Primitives;

namespace SchoolAttendance.Domain.Entities;

/// <summary>
/// Immutable audit log entry recording every write operation for compliance and traceability.
/// </summary>
public sealed class AuditLog : Entity
{
    private AuditLog() { }

    private AuditLog(
        Guid id,
        string tableName,
        Guid recordId,
        string action,
        string? oldValues,
        string? newValues,
        Guid? userId,
        string? ipAddress) : base(id)
    {
        TableName = Guard.AgainstNullOrWhiteSpace(tableName, nameof(tableName));
        RecordId = recordId;
        Action = Guard.AgainstNullOrWhiteSpace(action, nameof(action));
        OldValues = oldValues;
        NewValues = newValues;
        UserId = userId;
        IpAddress = ipAddress;
        Timestamp = DateTime.UtcNow;
    }

    public string TableName { get; private set; } = default!;
    public Guid RecordId { get; private set; }
    public Guid EntityId => RecordId;
    public string EntityName => TableName;
    public string Action { get; private set; } = default!;
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public Guid? UserId { get; private set; }
    public string? IpAddress { get; private set; }
    public DateTime Timestamp { get; private set; }

    public static AuditLog Create(
        string tableName,
        Guid recordId,
        string action,
        string? oldValues,
        string? newValues,
        Guid? userId,
        string? ipAddress) =>
        new(Guid.NewGuid(), tableName, recordId, action, oldValues, newValues, userId, ipAddress);

    public static AuditLog Create(
        Guid? userId,
        Guid entityId,
        string entityName,
        string action,
        string? oldValues,
        string? newValues,
        string? ipAddress) =>
        Create(entityName, entityId, action, oldValues, newValues, userId, ipAddress);
}
