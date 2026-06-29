using SchoolAttendance.Domain.Common.Guards;
using SchoolAttendance.Domain.Common.Primitives;
using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Domain.Entities;

/// <summary>
/// Records a student's attendance for a specific class session.
/// </summary>
public sealed class Attendance : Entity
{
    private Attendance() { }

    private Attendance(
        Guid id,
        Guid classId,
        Guid studentId,
        DateOnly date,
        AttendanceStatus status,
        string? remarks) : base(id)
    {
        ClassId = Guard.AgainstEmptyGuid(classId, nameof(classId));
        StudentId = Guard.AgainstEmptyGuid(studentId, nameof(studentId));
        Date = date;
        Status = status;
        Remarks = remarks;
    }

    public Guid ClassId { get; private set; }
    public Guid StudentId { get; private set; }
    public DateOnly Date { get; private set; }
    public AttendanceStatus Status { get; private set; }
    public string? Remarks { get; private set; }
    public DateTime? CheckInTime { get; private set; }

    public Class Class { get; private set; } = default!;
    public Student Student { get; private set; } = default!;
    public ICollection<AuditLog> AuditLogs { get; private set; } = [];

    public static Attendance Create(
        Guid classId,
        Guid studentId,
        DateOnly date,
        AttendanceStatus status,
        string? remarks = null) =>
        new(Guid.NewGuid(), classId, studentId, date, status, remarks);

    public void Update(AttendanceStatus status, string? remarks)
    {
        Status = status;
        Remarks = remarks;
    }

    public void RecordCheckIn() => CheckInTime = DateTime.UtcNow;
}
