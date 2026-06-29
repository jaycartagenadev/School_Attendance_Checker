using Microsoft.EntityFrameworkCore;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Persistence.Context;

namespace SchoolAttendance.Persistence.Repositories;

public sealed class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public async Task<RefreshToken?> GetActiveTokenAsync(string token, CancellationToken cancellationToken = default) =>
        await DbSet.FirstOrDefaultAsync(
            r => r.Token == token && !r.IsRevoked && r.ExpiresAt > DateTime.UtcNow,
            cancellationToken);

    public async Task RevokeAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var activeTokens = await DbSet
            .Where(r => r.UserId == userId && !r.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var t in activeTokens)
            t.Revoke(string.Empty, "system-revoke-all");
    }

    public async Task RemoveExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        var expired = await DbSet
            .Where(r => r.ExpiresAt <= DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        DbContext.RefreshTokens.RemoveRange(expired);
    }
}
