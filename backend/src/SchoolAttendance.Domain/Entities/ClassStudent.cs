using SchoolAttendance.Domain.Common.Primitives;

namespace SchoolAttendance.Domain.Entities;

/// <summary>
/// Join entity representing a student's enrollment in a class.
/// </summary>
public sealed class ClassStudent : Entity
{
    private ClassStudent() { }

    private ClassStudent(Guid id, Guid classId, Guid studentId, DateTime enrolledAt) : base(id)
    {
        ClassId = classId;
        StudentId = studentId;
        EnrolledAt = enrolledAt;
    }

    public Guid ClassId { get; private set; }
    public Guid StudentId { get; private set; }
    public DateTime EnrolledAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Class Class { get; private set; } = default!;
    public Student Student { get; private set; } = default!;

    public static ClassStudent Create(Guid classId, Guid studentId) =>
        new(Guid.NewGuid(), classId, studentId, DateTime.UtcNow);

    public void Reactivate()
    {
        IsActive = true;
        EnrolledAt = DateTime.UtcNow;
    }

    public void Unenroll() => IsActive = false;
}
