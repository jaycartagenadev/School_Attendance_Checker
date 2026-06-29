using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Persistence.Context;
using SchoolAttendance.Persistence.Repositories;

namespace SchoolAttendance.Persistence.UnitOfWork;

/// <summary>
/// EF Core implementation of Unit of Work. Coordinates all repositories and
/// wraps operations in a single database transaction when required.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(
        ApplicationDbContext context,
        IUserRepository users,
        IStudentRepository students,
        ITeacherRepository teachers,
        IClassRepository classes,
        IAttendanceRepository attendances,
        IRefreshTokenRepository refreshTokens)
    {
        _context = context;
        Users = users;
        Students = students;
        Teachers = teachers;
        Classes = classes;
        Attendances = attendances;
        RefreshTokens = refreshTokens;
    }

    public IUserRepository Users { get; }
    public IStudentRepository Students { get; }
    public ITeacherRepository Teachers { get; }
    public IClassRepository Classes { get; }
    public IAttendanceRepository Attendances { get; }
    public IRefreshTokenRepository RefreshTokens { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
