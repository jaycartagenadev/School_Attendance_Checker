using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Domain.Repositories;

public interface ITeacherRepository : IRepository<Teacher>
{
    Task<Teacher?> GetByEmployeeNumberAsync(string employeeNumber, CancellationToken cancellationToken = default);
    Task<Teacher?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> IsEmployeeNumberUniqueAsync(string employeeNumber, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Teacher> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
}
