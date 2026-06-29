using Microsoft.EntityFrameworkCore;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Enums;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Persistence.Context;

namespace SchoolAttendance.Persistence.Repositories;

public sealed class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
{
    public AttendanceRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public override async Task<Attendance?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Include(a => a.Class)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<Attendance?> GetByClassStudentDateAsync(
        Guid classId, Guid studentId, DateOnly date, CancellationToken cancellationToken = default) =>
        await DbSet.FirstOrDefaultAsync(
            a => a.ClassId == classId && a.StudentId == studentId && a.Date == date,
            cancellationToken);

    public async Task<IReadOnlyList<Attendance>> GetByClassAndDateAsync(
        Guid classId, DateOnly date, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Where(a => a.ClassId == classId && a.Date == date)
            .OrderBy(a => a.Student.User.LastName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Attendance>> GetByStudentAsync(
        Guid studentId, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        var query = DbSet.Include(a => a.Class).Where(a => a.StudentId == studentId);
        if (from.HasValue) query = query.Where(a => a.Date >= from.Value);
        if (to.HasValue) query = query.Where(a => a.Date <= to.Value);
        return await query.OrderByDescending(a => a.Date).ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Attendance> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, Guid? classId = null, Guid? studentId = null, DateOnly? date = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Include(a => a.Class)
            .AsQueryable();

        if (classId.HasValue) query = query.Where(a => a.ClassId == classId.Value);
        if (studentId.HasValue) query = query.Where(a => a.StudentId == studentId.Value);
        if (date.HasValue) query = query.Where(a => a.Date == date.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(a => a.Date)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<Dictionary<AttendanceStatus, int>> GetStatsByClassAsync(
        Guid classId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default) =>
        await DbSet
            .Where(a => a.ClassId == classId && a.Date >= from && a.Date <= to)
            .GroupBy(a => a.Status)
            .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
}
