using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Enums;
using SchoolAttendance.Domain.Services;
using SchoolAttendance.Persistence.Context;

namespace SchoolAttendance.Persistence.Seeding;

/// <summary>
/// Applies pending EF Core migrations and seeds essential reference data on startup.
/// Idempotent — safe to run on every application boot.
/// </summary>
public sealed class DatabaseSeeder
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IPasswordHasher _hasher;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        ApplicationDbContext dbContext,
        IPasswordHasher hasher,
        ILogger<DatabaseSeeder> logger)
    {
        _dbContext = dbContext;
        _hasher = hasher;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Applying pending database migrations...");
            await _dbContext.Database.MigrateAsync(cancellationToken);
            _logger.LogInformation("Migrations applied successfully.");

            await SeedAdministratorAsync(cancellationToken);
            await SeedSampleDataAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    private async Task SeedAdministratorAsync(CancellationToken cancellationToken)
    {
        const string adminEmail = "admin@school.edu";

        // IgnoreQueryFilters bypasses the global soft-delete filter.
        var exists = await _dbContext.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Email.Value == adminEmail, cancellationToken);

        if (exists)
        {
            _logger.LogDebug("Administrator account already exists — skipping.");
            return;
        }

        var admin = User.Create(
            firstName: "System",
            lastName: "Administrator",
            email: adminEmail,
            passwordHash: _hasher.Hash("Admin@123!"),
            role: UserRole.Administrator);

        _dbContext.Users.Add(admin);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Default administrator seeded. Email: {Email}", adminEmail);
    }

    private async Task SeedSampleDataAsync(CancellationToken cancellationToken)
    {
        var hasStudents = await _dbContext.Students
            .IgnoreQueryFilters()
            .AnyAsync(cancellationToken);

        if (hasStudents)
        {
            _logger.LogDebug("Sample data already exists — skipping.");
            return;
        }

        // Teacher: requires a linked User account.
        const string teacherEmail = "teacher@school.edu";
        var teacherUser = User.Create(
            firstName: "Jane",
            lastName: "Smith",
            email: teacherEmail,
            passwordHash: _hasher.Hash("Teacher@123!"),
            role: UserRole.Teacher);

        _dbContext.Users.Add(teacherUser);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var teacher = Teacher.Create(
            userId: teacherUser.Id,
            employeeNumber: "EMP-001",
            department: "Mathematics",
            hireDate: new DateOnly(2020, 1, 1),
            specialization: "Algebra & Calculus");

        _dbContext.Teachers.Add(teacher);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Class: requires code, academic year, and semester.
        var demoClass = Class.Create(
            name: "Grade 10 - Section A",
            code: "MATH-10A",
            teacherId: teacher.Id,
            academicYear: DateTime.UtcNow.Year,
            semester: "First",
            room: "Room 101");

        _dbContext.Classes.Add(demoClass);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Students: each requires a linked User account.
        var studentSeeds = new[]
        {
            (FirstName: "Alice", LastName: "Johnson",  Email: "alice@school.edu",   Number: "STU-001", Gender: Gender.Female, DoB: new DateOnly(2008, 3, 15)),
            (FirstName: "Bob",   LastName: "Williams", Email: "bob@school.edu",     Number: "STU-002", Gender: Gender.Male,   DoB: new DateOnly(2008, 7, 22)),
            (FirstName: "Carol", LastName: "Davis",    Email: "carol@school.edu",   Number: "STU-003", Gender: Gender.Female, DoB: new DateOnly(2008, 11, 8)),
        };

        foreach (var seed in studentSeeds)
        {
            var studentUser = User.Create(
                firstName: seed.FirstName,
                lastName: seed.LastName,
                email: seed.Email,
                passwordHash: _hasher.Hash("Student@123!"),
                role: UserRole.Student);

            _dbContext.Users.Add(studentUser);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var student = Student.Create(
                userId: studentUser.Id,
                studentNumber: seed.Number,
                dateOfBirth: seed.DoB,
                gender: seed.Gender);

            _dbContext.Students.Add(student);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Enroll in class via join entity.
            var enrollment = ClassStudent.Create(demoClass.Id, student.Id);
            _dbContext.ClassStudents.Add(enrollment);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Sample data seeded: 1 teacher, 1 class, {Count} students.", studentSeeds.Length);
    }
}
