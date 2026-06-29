using FluentAssertions;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Enums;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.ValueObjects;

namespace Application.Tests;

/// <summary>
/// Unit tests for domain entity behaviour and invariants.
/// Tests exercise the domain model in isolation — no database, no HTTP.
/// </summary>
public sealed class DomainEntityTests
{
    // ─── User ───────────────────────────────────────────────────────────────

    [Fact]
    public void User_Create_ShouldSetPropertiesCorrectly()
    {
        var user = User.Create("John", "Doe", "john.doe@school.com", "hashedpw", UserRole.Teacher);

        user.FirstName.Should().Be("John");
        user.LastName.Should().Be("Doe");
        user.Email.Value.Should().Be("john.doe@school.com");
        user.Role.Should().Be(UserRole.Teacher);
        user.IsActive.Should().BeTrue();
        user.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void User_Create_ShouldNormalizeEmailToLowercase()
    {
        var user = User.Create("Jane", "Smith", "JANE@SCHOOL.COM", "pw", UserRole.Student);
        user.Email.Value.Should().Be("jane@school.com");
    }

    [Fact]
    public void User_FullName_ShouldConcatenateFirstAndLastName()
    {
        var user = User.Create("Alice", "Wonder", "alice@school.com", "pw", UserRole.Administrator);
        user.FullName.Should().Be("Alice Wonder");
    }

    [Fact]
    public void User_SoftDelete_ShouldSetIsDeletedAndDeletedAt()
    {
        var user = User.Create("Bob", "Builder", "bob@school.com", "pw", UserRole.Teacher);
        user.SoftDelete("admin");

        user.IsDeleted.Should().BeTrue();
        user.DeletedAt.Should().NotBeNull();
        user.DeletedBy.Should().Be("admin");
    }

    [Fact]
    public void User_Deactivate_ShouldSetIsActiveFalse()
    {
        var user = User.Create("Test", "User", "test@school.com", "pw", UserRole.Student);
        user.Deactivate();
        user.IsActive.Should().BeFalse();
    }

    // ─── Email Value Object ─────────────────────────────────────────────────

    [Theory]
    [InlineData("user@example.com")]
    [InlineData("USER@EXAMPLE.COM")]
    [InlineData("user.name+tag@sub.domain.org")]
    public void Email_Create_ShouldAcceptValidEmails(string emailAddress)
    {
        var action = () => Email.Create(emailAddress);
        action.Should().NotThrow();
    }

    [Theory]
    [InlineData("")]
    [InlineData("notanemail")]
    [InlineData("@missing-user.com")]
    [InlineData("missing-domain@")]
    public void Email_Create_ShouldRejectInvalidEmails(string emailAddress)
    {
        var action = () => Email.Create(emailAddress);
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Email_Equality_ShouldBeValueBased()
    {
        var e1 = Email.Create("user@example.com");
        var e2 = Email.Create("USER@EXAMPLE.COM");
        e1.Should().Be(e2);
    }

    // ─── Student ────────────────────────────────────────────────────────────

    [Fact]
    public void Student_Create_ShouldSetPropertiesCorrectly()
    {
        var userId = Guid.NewGuid();
        var student = Student.Create(userId, "STU-001", new DateOnly(2005, 1, 15), Gender.Male);

        student.UserId.Should().Be(userId);
        student.StudentNumber.Should().Be("STU-001");
        student.DateOfBirth.Should().Be(new DateOnly(2005, 1, 15));
        student.Gender.Should().Be(Gender.Male);
        student.Id.Should().NotBe(Guid.Empty);
    }

    // ─── Attendance ─────────────────────────────────────────────────────────

    [Fact]
    public void Attendance_Create_ShouldSetStatusCorrectly()
    {
        var classId = Guid.NewGuid();
        var studentId = Guid.NewGuid();
        var date = DateOnly.FromDateTime(DateTime.Today);

        var attendance = Attendance.Create(classId, studentId, date, AttendanceStatus.Present, "On time");

        attendance.ClassId.Should().Be(classId);
        attendance.StudentId.Should().Be(studentId);
        attendance.Date.Should().Be(date);
        attendance.Status.Should().Be(AttendanceStatus.Present);
        attendance.Remarks.Should().Be("On time");
    }

    [Fact]
    public void Attendance_Update_ShouldChangeStatus()
    {
        var attendance = Attendance.Create(Guid.NewGuid(), Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Today), AttendanceStatus.Present);
        attendance.Update(AttendanceStatus.Late, "Arrived late");

        attendance.Status.Should().Be(AttendanceStatus.Late);
        attendance.Remarks.Should().Be("Arrived late");
    }

    // ─── Guard Clauses ──────────────────────────────────────────────────────

    [Fact]
    public void User_Create_ShouldThrowOnEmptyFirstName()
    {
        var action = () => User.Create("", "Doe", "test@test.com", "pw", UserRole.Teacher);
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void RefreshToken_Create_ShouldTrackIpAndExpiry()
    {
        var userId = Guid.NewGuid();
        var expiry = DateTime.UtcNow.AddDays(7);
        var token = RefreshToken.Create(userId, "random-token-value", expiry, "192.168.1.1");

        token.UserId.Should().Be(userId);
        token.IsActive.Should().BeTrue();
        token.IsRevoked.Should().BeFalse();
        token.CreatedByIp.Should().Be("192.168.1.1");
    }

    [Fact]
    public void RefreshToken_Revoke_ShouldMarkAsRevoked()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddDays(7), "127.0.0.1");
        token.Revoke("new-token", "127.0.0.1");

        token.IsRevoked.Should().BeTrue();
        token.RevokedAt.Should().NotBeNull();
        token.IsActive.Should().BeFalse();
    }
}
