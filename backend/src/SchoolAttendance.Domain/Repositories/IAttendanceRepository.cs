using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Domain.Repositories;

public interface IAttendanceRepository : IRepository<Attendance>
{
    Task<Attendance?> GetByClassStudentDateAsync(Guid classId, Guid studentId, DateOnly date, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Attendance>> GetByClassAndDateAsync(Guid classId, DateOnly date, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Attendance>> GetByStudentAsync(Guid studentId, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Attendance> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, Guid? classId = null, Guid? studentId = null, DateOnly? date = null, CancellationToken cancellationToken = default);
    Task<Dictionary<AttendanceStatus, int>> GetStatsByClassAsync(Guid classId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
}
