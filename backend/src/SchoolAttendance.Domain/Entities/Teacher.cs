using SchoolAttendance.Domain.Common.Guards;
using SchoolAttendance.Domain.Common.Primitives;
using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Domain.Entities;

/// <summary>
/// Represents a teacher in the school.
/// </summary>
public sealed class Teacher : Entity
{
    private Teacher() { }

    private Teacher(
        Guid id,
        Guid userId,
        string employeeNumber,
        string department,
        DateOnly hireDate) : base(id)
    {
        UserId = Guard.AgainstEmptyGuid(userId, nameof(userId));
        EmployeeNumber = Guard.AgainstNullOrWhiteSpace(employeeNumber, nameof(employeeNumber));
        Department = Guard.AgainstNullOrWhiteSpace(department, nameof(department));
        HireDate = hireDate;
    }

    public Guid UserId { get; private set; }
    public string EmployeeNumber { get; private set; } = default!;
    public string Department { get; private set; } = default!;
    public DateOnly HireDate { get; private set; }
    public string? Specialization { get; private set; }

    public User User { get; private set; } = default!;
    public ICollection<Class> Classes { get; private set; } = [];

    public static Teacher Create(
        Guid userId,
        string employeeNumber,
        string department,
        DateOnly hireDate,
        string? specialization = null) =>
        new(Guid.NewGuid(), userId, employeeNumber, department, hireDate)
        {
            Specialization = specialization
        };

    public void Update(string department, string? specialization)
    {
        Department = Guard.AgainstNullOrWhiteSpace(department, nameof(department));
        Specialization = specialization;
    }
}
