using Microsoft.EntityFrameworkCore;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Persistence.Context;

namespace SchoolAttendance.Persistence.Repositories;

public sealed class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public override async Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await DbSet.Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<Student?> GetByStudentNumberAsync(string studentNumber, CancellationToken cancellationToken = default) =>
        await DbSet.Include(s => s.User)
            .FirstOrDefaultAsync(s => s.StudentNumber == studentNumber, cancellationToken);

    public async Task<Student?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await DbSet.Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

    public async Task<bool> IsStudentNumberUniqueAsync(string studentNumber, CancellationToken cancellationToken = default) =>
        !await DbSet.AnyAsync(s => s.StudentNumber == studentNumber, cancellationToken);

    public async Task<(IReadOnlyList<Student> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search = null, CancellationToken cancellationToken = default)
    {
        var query = DbSet.Include(s => s.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(s =>
                s.StudentNumber.ToLower().Contains(term) ||
                s.User.FirstName.ToLower().Contains(term) ||
                s.User.LastName.ToLower().Contains(term) ||
                s.User.Email.Value.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(s => s.User.LastName)
            .ThenBy(s => s.User.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}
