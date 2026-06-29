using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Application.Features.Attendance.Commands.BulkMarkAttendance;
using SchoolAttendance.Application.Features.Attendance.Commands.MarkAttendance;
using SchoolAttendance.Application.Features.Attendance.Commands.UpdateAttendance;
using SchoolAttendance.Application.Features.Attendance.Queries.GetAttendanceByClass;
using SchoolAttendance.Application.Features.Attendance.Queries.GetAttendanceByStudent;

namespace SchoolAttendance.API.Controllers.v1;

[Authorize]
[Route("api/v1/attendance")]
public sealed class AttendanceController : ApiControllerBase
{
    [HttpGet("class/{classId:guid}")]
    public async Task<IActionResult> GetByClass(
        Guid classId,
        [FromQuery] DateOnly date,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetAttendanceByClassQuery(classId, date, page, pageSize), ct);
        return OkResponse(result);
    }

    [HttpGet("student/{studentId:guid}")]
    public async Task<IActionResult> GetByStudent(
        Guid studentId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetAttendanceByStudentQuery(studentId, from, to, page, pageSize), ct);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> Mark([FromBody] MarkAttendanceRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new MarkAttendanceCommand(
            request.ClassId,
            request.StudentId,
            request.Date,
            request.Status,
            request.Remarks), ct);

        return OkResponse(result, "Attendance marked successfully.");
    }

    [HttpPost("bulk")]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> BulkMark([FromBody] BulkMarkAttendanceRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new BulkMarkAttendanceCommand(
            request.ClassId,
            request.Date,
            request.Items), ct);

        return OkResponse(result, "Attendance marked successfully.");
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAttendanceRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new UpdateAttendanceCommand(id, request.Status, request.Remarks), ct);
        return OkResponse(result, "Attendance updated successfully.");
    }
}
