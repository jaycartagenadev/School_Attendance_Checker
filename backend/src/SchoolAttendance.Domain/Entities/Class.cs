using SchoolAttendance.Domain.Common.Guards;
using SchoolAttendance.Domain.Common.Primitives;

namespace SchoolAttendance.Domain.Entities;

/// <summary>
/// Represents a class (section) in the school with a teacher and enrolled students.
/// </summary>
public sealed class Class : Entity
{
    private Class() { }

    private Class(
        Guid id,
        string name,
        string code,
        Guid teacherId,
        int academicYear,
        string semester) : base(id)
    {
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Code = Guard.AgainstNullOrWhiteSpace(code, nameof(code));
        TeacherId = Guard.AgainstEmptyGuid(teacherId, nameof(teacherId));
        AcademicYear = academicYear;
        Semester = Guard.AgainstNullOrWhiteSpace(semester, nameof(semester));
    }

    public string Name { get; private set; } = default!;
    public string Code { get; private set; } = default!;
    public Guid TeacherId { get; private set; }
    public int AcademicYear { get; private set; }
    public string Semester { get; private set; } = default!;
    public string? Room { get; private set; }
    public string? Schedule { get; private set; }

    public Teacher Teacher { get; private set; } = default!;
    public ICollection<ClassStudent> ClassStudents { get; private set; } = [];
    public ICollection<Attendance> Attendances { get; private set; } = [];

    public static Class Create(
        string name,
        string code,
        Guid teacherId,
        int academicYear,
        string semester,
        string? room = null,
        string? schedule = null) =>
        new(Guid.NewGuid(), name, code, teacherId, academicYear, semester)
        {
            Room = room,
            Schedule = schedule
        };

    public void Update(string name, string? room, string? schedule)
    {
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Room = room;
        Schedule = schedule;
    }

    public void AssignTeacher(Guid teacherId) =>
        TeacherId = Guard.AgainstEmptyGuid(teacherId, nameof(teacherId));

    public void EnrollStudent(Guid studentId)
    {
        Guard.AgainstEmptyGuid(studentId, nameof(studentId));

        var enrollment = ClassStudents.FirstOrDefault(cs => cs.StudentId == studentId);
        if (enrollment is null)
        {
            ClassStudents.Add(ClassStudent.Create(Id, studentId));
            return;
        }

        enrollment.Reactivate();
    }

    public void RemoveStudent(Guid studentId)
    {
        Guard.AgainstEmptyGuid(studentId, nameof(studentId));

        var enrollment = ClassStudents.FirstOrDefault(cs => cs.StudentId == studentId && cs.IsActive);
        enrollment?.Unenroll();
    }
}
