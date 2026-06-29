using AutoMapper;
using FluentAssertions;
using Moq;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Application.Contracts.Students;
using SchoolAttendance.Application.Features.Attendance.Commands.MarkAttendance;
using SchoolAttendance.Application.Features.Auth.Commands.Login;
using SchoolAttendance.Application.Features.Students.Commands.CreateStudent;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Enums;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Domain.Services;
using DomainAttendance = SchoolAttendance.Domain.Entities.Attendance;

namespace Application.Tests;

// ────────────────────────────────────────────────────────────────────────────────
// LoginCommandHandler Tests
// ────────────────────────────────────────────────────────────────────────────────
public sealed class LoginCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IRefreshTokenRepository> _tokenRepo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly Mock<IClientIpService> _ipService = new();
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _uow.Setup(u => u.Users).Returns(_userRepo.Object);
        _uow.Setup(u => u.RefreshTokens).Returns(_tokenRepo.Object);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _ipService.Setup(s => s.GetClientIp()).Returns("127.0.0.1");

        _handler = new LoginCommandHandler(
            _uow.Object,
            _hasher.Object,
            _jwt.Object,
            _ipService.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsLoginResponse()
    {
        var user = User.Create("Jane", "Doe", "jane@school.edu", "hashed", UserRole.Teacher);
        var command = new LoginCommand("jane@school.edu", "secret");

        _userRepo.Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _hasher.Setup(h => h.Verify(command.Password, user.PasswordHash)).Returns(true);
        _jwt.Setup(j => j.GenerateAccessToken(user)).Returns("access-token");
        _jwt.Setup(j => j.GenerateRefreshToken()).Returns(("refresh-token", DateTime.UtcNow.AddDays(7)));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.AccessToken.Should().Be("access-token");
        result.RefreshToken.Should().Be("refresh-token");
        result.User.Email.Should().Be("jane@school.edu");
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UserNotFound_ThrowsUnauthorizedException()
    {
        var command = new LoginCommand("nobody@school.edu", "secret");
        _userRepo.Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_InactiveUser_ThrowsUnauthorizedException()
    {
        var user = User.Create("Jane", "Doe", "jane@school.edu", "hashed", UserRole.Teacher);
        user.Deactivate();
        var command = new LoginCommand("jane@school.edu", "secret");

        _userRepo.Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*deactivated*");
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsUnauthorizedException()
    {
        var user = User.Create("Jane", "Doe", "jane@school.edu", "hashed", UserRole.Teacher);
        var command = new LoginCommand("jane@school.edu", "wrong-password");

        _userRepo.Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _hasher.Setup(h => h.Verify(command.Password, user.PasswordHash)).Returns(false);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*Invalid email or password*");
    }
}

// ────────────────────────────────────────────────────────────────────────────────
// CreateStudentCommandHandler Tests
// ────────────────────────────────────────────────────────────────────────────────
public sealed class CreateStudentCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IStudentRepository> _studentRepo = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly CreateStudentCommandHandler _handler;

    public CreateStudentCommandHandlerTests()
    {
        _uow.Setup(u => u.Students).Returns(_studentRepo.Object);
        _uow.Setup(u => u.Users).Returns(_userRepo.Object);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed-pw");

        _handler = new CreateStudentCommandHandler(_uow.Object, _mapper.Object, _hasher.Object);
    }

    private static CreateStudentCommand ValidCommand() =>
        new(
            "Alice", "Smith", null,
            "alice@school.edu", "Password@1",
            "STU-001",
            new DateOnly(2005, 6, 15),
            Gender.Female);

    [Fact]
    public async Task Handle_ValidRequest_CreatesStudentAndReturnsDto()
    {
        var command = ValidCommand();
        var user = User.Create(command.FirstName, command.LastName, command.Email, "hashed-pw", UserRole.Student);
        var student = Student.Create(user.Id, command.StudentNumber, command.DateOfBirth, command.Gender);
        student.GetType().GetProperty("User")?.SetValue(student, user);

        _studentRepo.Setup(r => r.IsStudentNumberUniqueAsync(command.StudentNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepo.Setup(r => r.IsEmailUniqueAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _studentRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(student);
        _mapper.Setup(m => m.Map<StudentDto>(student))
            .Returns(new StudentDto(student.Id, user.Id, "Alice Smith", command.Email, command.StudentNumber,
                command.DateOfBirth, command.Gender, null, null, null, null, null, null, student.CreatedAt));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.StudentNumber.Should().Be("STU-001");
        _uow.Verify(u => u.Users.Add(It.IsAny<User>()), Times.Once);
        _uow.Verify(u => u.Students.Add(It.IsAny<Student>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateStudentNumber_ThrowsConflictException()
    {
        var command = ValidCommand();
        _studentRepo.Setup(r => r.IsStudentNumberUniqueAsync(command.StudentNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _userRepo.Setup(r => r.IsEmailUniqueAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<ConflictException>()
            .WithMessage("*STU-001*");
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ThrowsConflictException()
    {
        var command = ValidCommand();
        _studentRepo.Setup(r => r.IsStudentNumberUniqueAsync(command.StudentNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepo.Setup(r => r.IsEmailUniqueAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<ConflictException>()
            .WithMessage("*alice@school.edu*");
    }
}

// ────────────────────────────────────────────────────────────────────────────────
// MarkAttendanceCommandHandler Tests
// ────────────────────────────────────────────────────────────────────────────────
public sealed class MarkAttendanceCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IClassRepository> _classRepo = new();
    private readonly Mock<IAttendanceRepository> _attendanceRepo = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly MarkAttendanceCommandHandler _handler;

    private static readonly Guid ClassId = Guid.NewGuid();
    private static readonly Guid StudentId = Guid.NewGuid();
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    public MarkAttendanceCommandHandlerTests()
    {
        _uow.Setup(u => u.Classes).Returns(_classRepo.Object);
        _uow.Setup(u => u.Attendances).Returns(_attendanceRepo.Object);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _handler = new MarkAttendanceCommandHandler(_uow.Object, _mapper.Object);
    }

    private static Class BuildClassWithStudent(Guid classId, Guid studentId)
    {
        var @class = Class.Create("Math 101", "MATH101", Guid.NewGuid(), 2025, "1st");
        @class.EnrollStudent(studentId);
        return @class;
    }

    [Fact]
    public async Task Handle_ValidRequest_MarksAttendanceAndReturnsDto()
    {
        var @class = BuildClassWithStudent(ClassId, StudentId);
        var command = new MarkAttendanceCommand(ClassId, StudentId, Today, AttendanceStatus.Present, null);

        var attendance = DomainAttendance.Create(ClassId, StudentId, Today, AttendanceStatus.Present);
        var dto = new AttendanceDto(attendance.Id, ClassId, "Math 101", StudentId, "Alice Smith",
            "STU-001", Today, AttendanceStatus.Present, null, null, attendance.CreatedAt);

        _classRepo.Setup(r => r.GetWithStudentsAsync(ClassId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(@class);
        _attendanceRepo.Setup(r => r.GetByClassStudentDateAsync(ClassId, StudentId, Today, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainAttendance?)null);
        _attendanceRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(attendance);
        _mapper.Setup(m => m.Map<AttendanceDto>(attendance)).Returns(dto);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Status.Should().Be(AttendanceStatus.Present);
        _uow.Verify(u => u.Attendances.Add(It.IsAny<DomainAttendance>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ClassNotFound_ThrowsNotFoundException()
    {
        var command = new MarkAttendanceCommand(ClassId, StudentId, Today, AttendanceStatus.Present, null);
        _classRepo.Setup(r => r.GetWithStudentsAsync(ClassId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Class?)null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_StudentNotEnrolled_ThrowsForbiddenException()
    {
        var @class = Class.Create("Math 101", "MATH101", Guid.NewGuid(), 2025, "1st");
        var command = new MarkAttendanceCommand(ClassId, StudentId, Today, AttendanceStatus.Present, null);

        _classRepo.Setup(r => r.GetWithStudentsAsync(ClassId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(@class);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<ForbiddenException>()
            .WithMessage("*not enrolled*");
    }

    [Fact]
    public async Task Handle_AttendanceAlreadyMarked_ThrowsConflictException()
    {
        var @class = BuildClassWithStudent(ClassId, StudentId);
        var command = new MarkAttendanceCommand(ClassId, StudentId, Today, AttendanceStatus.Present, null);
        var existing = DomainAttendance.Create(ClassId, StudentId, Today, AttendanceStatus.Present);

        _classRepo.Setup(r => r.GetWithStudentsAsync(ClassId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(@class);
        _attendanceRepo.Setup(r => r.GetByClassStudentDateAsync(ClassId, StudentId, Today, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<ConflictException>()
            .WithMessage("*already been marked*");
    }
}
