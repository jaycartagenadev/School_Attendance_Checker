using SchoolAttendance.Domain.Enums;

namespace SchoolAttendance.Application.Contracts.Attendance;

public sealed record AttendanceDto(
    Guid Id,
    Guid ClassId,
    string ClassName,
    Guid StudentId,
    string StudentName,
    string StudentNumber,
    DateOnly Date,
    AttendanceStatus Status,
    string? Remarks,
    DateTime? CheckInTime,
    DateTime CreatedAt);

public sealed record MarkAttendanceRequest(
    Guid ClassId,
    Guid StudentId,
    DateOnly Date,
    AttendanceStatus Status,
    string? Remarks = null);

public sealed record BulkMarkAttendanceRequest(
    Guid ClassId,
    DateOnly Date,
    IReadOnlyList<BulkAttendanceItem> Items);

public sealed record BulkAttendanceItem(
    Guid StudentId,
    AttendanceStatus Status,
    string? Remarks = null);

public sealed record UpdateAttendanceRequest(
    AttendanceStatus Status,
    string? Remarks);

public sealed record AttendanceQueryRequest(
    int Page = 1,
    int PageSize = 20,
    Guid? ClassId = null,
    Guid? StudentId = null,
    DateOnly? Date = null);
