namespace SchoolAttendance.Domain.Repositories;

/// <summary>
/// Unit of Work pattern: coordinates transaction across multiple repositories.
/// </summary>
public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IStudentRepository Students { get; }
    ITeacherRepository Teachers { get; }
    IClassRepository Classes { get; }
    IAttendanceRepository Attendances { get; }
    IRefreshTokenRepository RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
