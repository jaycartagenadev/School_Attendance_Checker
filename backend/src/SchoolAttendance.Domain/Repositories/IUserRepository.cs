using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Domain.Repositories;

/// <summary>
/// User-specific repository operations beyond the generic interface.
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetWithRefreshTokensAsync(Guid userId, CancellationToken cancellationToken = default);
}
