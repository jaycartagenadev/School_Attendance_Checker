using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Domain.Repositories;

public interface IClassRepository : IRepository<Class>
{
    Task<Class?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<Class?> GetWithStudentsAsync(Guid classId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Class>> GetByTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Class> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
}
