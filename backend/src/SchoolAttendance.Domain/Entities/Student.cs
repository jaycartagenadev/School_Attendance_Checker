using SchoolAttendance.Domain.Common.Guards;
using SchoolAttendance.Domain.Common.Primitives;
using SchoolAttendance.Domain.Enums;
using SchoolAttendance.Domain.ValueObjects;

namespace SchoolAttendance.Domain.Entities;

/// <summary>
/// Represents a student enrolled in the school.
/// </summary>
public sealed class Student : Entity
{
    private Student() { }

    private Student(
        Guid id,
        Guid userId,
        string studentNumber,
        DateOnly dateOfBirth,
        Gender gender,
        string? guardianName,
        string? guardianContact) : base(id)
    {
        UserId = Guard.AgainstEmptyGuid(userId, nameof(userId));
        StudentNumber = Guard.AgainstNullOrWhiteSpace(studentNumber, nameof(studentNumber));
        DateOfBirth = dateOfBirth;
        Gender = gender;
        GuardianName = guardianName;
        GuardianContact = guardianContact;
    }

    public Guid UserId { get; private set; }
    public string StudentNumber { get; private set; } = default!;
    public DateOnly DateOfBirth { get; private set; }
    public Gender Gender { get; private set; }
    public string? GuardianName { get; private set; }
    public string? GuardianContact { get; private set; }
    public int? GradeLevel { get; private set; }
    public string? Section { get; private set; }
    public string? Address { get; private set; }

    public User User { get; private set; } = default!;
    public ICollection<Attendance> Attendances { get; private set; } = [];
    public ICollection<ClassStudent> ClassStudents { get; private set; } = [];

    public static Student Create(
        Guid userId,
        string studentNumber,
        DateOnly dateOfBirth,
        Gender gender,
        string? guardianName = null,
        string? guardianContact = null) =>
        new(Guid.NewGuid(), userId, studentNumber, dateOfBirth, gender, guardianName, guardianContact);

    public void Update(
        DateOnly dateOfBirth,
        Gender gender,
        int? gradeLevel,
        string? section,
        string? address,
        string? guardianName,
        string? guardianContact)
    {
        DateOfBirth = dateOfBirth;
        Gender = gender;
        GradeLevel = gradeLevel;
        Section = section;
        Address = address;
        GuardianName = guardianName;
        GuardianContact = guardianContact;
    }
}
