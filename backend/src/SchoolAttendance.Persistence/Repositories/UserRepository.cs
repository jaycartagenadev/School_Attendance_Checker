using Microsoft.EntityFrameworkCore;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Persistence.Context;

namespace SchoolAttendance.Persistence.Repositories;

public sealed class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email.Value == email.ToLowerInvariant(), cancellationToken);

    public async Task<bool> IsEmailUniqueAsync(string email, CancellationToken cancellationToken = default) =>
        !await DbSet.AnyAsync(u => u.Email.Value == email.ToLowerInvariant(), cancellationToken);

    public async Task<User?> GetWithRefreshTokensAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(u => u.RefreshTokens.Where(t => t.IsRevoked == false))
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
}
