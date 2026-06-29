using FluentAssertions;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Enums;

namespace Application.Tests;

/// <summary>
/// Unit tests for Teacher, Class, ClassStudent, and AuditLog domain entities.
/// </summary>
public sealed class DomainEntityExtendedTests
{
    // ─── Teacher ────────────────────────────────────────────────────────────

    [Fact]
    public void Teacher_Create_ShouldSetAllProperties()
    {
        var userId = Guid.NewGuid();
        var hireDate = new DateOnly(2020, 9, 1);

        var teacher = Teacher.Create(
            userId: userId,
            employeeNumber: "EMP-001",
            department: "Mathematics",
            hireDate: hireDate,
            specialization: "Algebra");

        teacher.UserId.Should().Be(userId);
        teacher.EmployeeNumber.Should().Be("EMP-001");
        teacher.Department.Should().Be("Mathematics");
        teacher.HireDate.Should().Be(hireDate);
        teacher.Specialization.Should().Be("Algebra");
        teacher.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Teacher_Create_WithoutSpecialization_ShouldHaveNullSpecialization()
    {
        var teacher = Teacher.Create(
            userId: Guid.NewGuid(),
            employeeNumber: "EMP-002",
            department: "Physics",
            hireDate: new DateOnly(2019, 1, 1));

        teacher.Specialization.Should().BeNull();
    }

    [Fact]
    public void Teacher_Update_ShouldChangeDepartmentAndSpecialization()
    {
        var teacher = Teacher.Create(Guid.NewGuid(), "EMP-003", "Chemistry", new DateOnly(2021, 3, 1));

        teacher.Update("Biology", "Microbiology");

        teacher.Department.Should().Be("Biology");
        teacher.Specialization.Should().Be("Microbiology");
    }

    [Fact]
    public void Teacher_Create_ShouldThrowOnEmptyEmployeeNumber()
    {
        var act = () => Teacher.Create(Guid.NewGuid(), "", "Science", new DateOnly(2022, 1, 1));
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Teacher_Create_ShouldThrowOnEmptyGuid()
    {
        var act = () => Teacher.Create(Guid.Empty, "EMP-999", "Art", new DateOnly(2022, 1, 1));
        act.Should().Throw<ArgumentException>();
    }

    // ─── Class ──────────────────────────────────────────────────────────────

    [Fact]
    public void Class_Create_ShouldSetAllProperties()
    {
        var teacherId = Guid.NewGuid();

        var @class = Class.Create(
            name: "Grade 10 - Math",
            code: "MATH-10A",
            teacherId: teacherId,
            academicYear: 2024,
            semester: "First",
            room: "Room 101",
            schedule: "MWF 8-9 AM");

        @class.Name.Should().Be("Grade 10 - Math");
        @class.Code.Should().Be("MATH-10A");
        @class.TeacherId.Should().Be(teacherId);
        @class.AcademicYear.Should().Be(2024);
        @class.Semester.Should().Be("First");
        @class.Room.Should().Be("Room 101");
        @class.Schedule.Should().Be("MWF 8-9 AM");
        @class.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Class_Create_WithOptionalFieldsOmitted_ShouldHaveNulls()
    {
        var @class = Class.Create("Physics 101", "PHY-101", Guid.NewGuid(), 2024, "Second");

        @class.Room.Should().BeNull();
        @class.Schedule.Should().BeNull();
    }

    [Fact]
    public void Class_Update_ShouldChangeMutableFields()
    {
        var @class = Class.Create("Old Name", "CODE-001", Guid.NewGuid(), 2024, "First");

        @class.Update("New Name", "Room 202", "TTH 10-11 AM");

        @class.Name.Should().Be("New Name");
        @class.Room.Should().Be("Room 202");
        @class.Schedule.Should().Be("TTH 10-11 AM");
    }

    [Fact]
    public void Class_AssignTeacher_ShouldUpdateTeacherId()
    {
        var @class = Class.Create("Chem", "CHEM-11", Guid.NewGuid(), 2024, "First");
        var newTeacherId = Guid.NewGuid();

        @class.AssignTeacher(newTeacherId);

        @class.TeacherId.Should().Be(newTeacherId);
    }

    [Fact]
    public void Class_Create_ShouldThrowOnEmptyName()
    {
        var act = () => Class.Create("", "CODE", Guid.NewGuid(), 2024, "First");
        act.Should().Throw<ArgumentException>();
    }

    // ─── ClassStudent ────────────────────────────────────────────────────────

    [Fact]
    public void ClassStudent_Create_ShouldSetIsActiveTrue()
    {
        var classId = Guid.NewGuid();
        var studentId = Guid.NewGuid();

        var enrollment = ClassStudent.Create(classId, studentId);

        enrollment.ClassId.Should().Be(classId);
        enrollment.StudentId.Should().Be(studentId);
        enrollment.IsActive.Should().BeTrue();
        enrollment.EnrolledAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void ClassStudent_Unenroll_ShouldSetIsActiveFalse()
    {
        var enrollment = ClassStudent.Create(Guid.NewGuid(), Guid.NewGuid());

        enrollment.Unenroll();

        enrollment.IsActive.Should().BeFalse();
    }

    // ─── AuditLog ───────────────────────────────────────────────────────────

    [Fact]
    public void AuditLog_Create_ShouldCaptureAllFields()
    {
        var userId = Guid.NewGuid();
        var recordId = Guid.NewGuid();

        var log = AuditLog.Create(
            tableName: "attendances",
            recordId: recordId,
            action: "Update",
            oldValues: """{"Status":"Present"}""",
            newValues: """{"Status":"Late"}""",
            userId: userId,
            ipAddress: "192.168.1.1");

        log.TableName.Should().Be("attendances");
        log.RecordId.Should().Be(recordId);
        log.Action.Should().Be("Update");
        log.OldValues.Should().Contain("Present");
        log.NewValues.Should().Contain("Late");
        log.UserId.Should().Be(userId);
        log.IpAddress.Should().Be("192.168.1.1");
        log.Id.Should().NotBe(Guid.Empty);
        log.Timestamp.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    // ─── Student Update ──────────────────────────────────────────────────────

    [Fact]
    public void Student_Update_ShouldChangeMutableFields()
    {
        var student = Student.Create(Guid.NewGuid(), "STU-004", new DateOnly(2007, 6, 15), Gender.Female);

        student.Update(
            dateOfBirth: new DateOnly(2007, 6, 15),
            gender: Gender.Female,
            gradeLevel: 10,
            section: "A",
            address: "123 Main St",
            guardianName: "Mary Johnson",
            guardianContact: "555-1234");

        student.GradeLevel.Should().Be(10);
        student.Section.Should().Be("A");
        student.Address.Should().Be("123 Main St");
        student.GuardianName.Should().Be("Mary Johnson");
        student.GuardianContact.Should().Be("555-1234");
    }

    // ─── Soft Delete via Entity base ─────────────────────────────────────────

    [Fact]
    public void Entity_SoftDelete_ShouldSetDeletedFields()
    {
        var student = Student.Create(Guid.NewGuid(), "STU-DEL", new DateOnly(2008, 1, 1), Gender.Male);

        student.SoftDelete("admin@school.edu");

        student.IsDeleted.Should().BeTrue();
        student.DeletedAt.Should().NotBeNull();
        student.DeletedBy.Should().Be("admin@school.edu");
    }

    [Fact]
    public void Entity_SoftDelete_IsIdempotent()
    {
        var student = Student.Create(Guid.NewGuid(), "STU-IDEM", new DateOnly(2008, 1, 1), Gender.Male);

        student.SoftDelete("admin");
        student.SoftDelete("admin2");

        // Even after second call, entity is still marked deleted
        student.IsDeleted.Should().BeTrue();
        student.DeletedBy.Should().Be("admin2");
    }
}
