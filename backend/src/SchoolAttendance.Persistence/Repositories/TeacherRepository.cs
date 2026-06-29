using Microsoft.EntityFrameworkCore;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Persistence.Context;

namespace SchoolAttendance.Persistence.Repositories;

public sealed class TeacherRepository : Repository<Teacher>, ITeacherRepository
{
    public TeacherRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public override async Task<Teacher?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await DbSet.Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<Teacher?> GetByEmployeeNumberAsync(string employeeNumber, CancellationToken cancellationToken = default) =>
        await DbSet.Include(t => t.User)
            .FirstOrDefaultAsync(t => t.EmployeeNumber == employeeNumber, cancellationToken);

    public async Task<Teacher?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await DbSet.Include(t => t.User)
            .FirstOrDefaultAsync(t => t.UserId == userId, cancellationToken);

    public async Task<bool> IsEmployeeNumberUniqueAsync(string employeeNumber, CancellationToken cancellationToken = default) =>
        !await DbSet.AnyAsync(t => t.EmployeeNumber == employeeNumber, cancellationToken);

    public async Task<(IReadOnlyList<Teacher> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search = null, CancellationToken cancellationToken = default)
    {
        var query = DbSet.Include(t => t.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(t =>
                t.EmployeeNumber.ToLower().Contains(term) ||
                t.Department.ToLower().Contains(term) ||
                t.User.FirstName.ToLower().Contains(term) ||
                t.User.LastName.ToLower().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(t => t.User.LastName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}
