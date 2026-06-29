using Microsoft.EntityFrameworkCore;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Persistence.Context;

namespace SchoolAttendance.Persistence.Repositories;

public sealed class ClassRepository : Repository<Class>, IClassRepository
{
    public ClassRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public override async Task<Class?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(c => c.Teacher).ThenInclude(t => t.User)
            .Include(c => c.ClassStudents).ThenInclude(cs => cs.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<Class?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        await DbSet.Include(c => c.Teacher).ThenInclude(t => t.User)
            .FirstOrDefaultAsync(c => c.Code == code, cancellationToken);

    public async Task<Class?> GetWithStudentsAsync(Guid classId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(c => c.Teacher).ThenInclude(t => t.User)
            .Include(c => c.ClassStudents)
                .ThenInclude(cs => cs.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);

    public async Task<IReadOnlyList<Class>> GetByTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default) =>
        await DbSet.Where(c => c.TeacherId == teacherId).ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<Class> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search = null, CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(c => c.Teacher).ThenInclude(t => t.User)
            .Include(c => c.ClassStudents)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(term) ||
                c.Code.ToLower().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}
