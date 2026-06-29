using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolAttendance.Application.Contracts.Classes;
using SchoolAttendance.Application.Features.Classes.Commands.CreateClass;
using SchoolAttendance.Application.Features.Classes.Commands.DeleteClass;
using SchoolAttendance.Application.Features.Classes.Commands.EnrollStudent;
using SchoolAttendance.Application.Features.Classes.Commands.UnenrollStudent;
using SchoolAttendance.Application.Features.Classes.Commands.UpdateClass;
using SchoolAttendance.Application.Features.Classes.Queries.GetClassById;
using SchoolAttendance.Application.Features.Classes.Queries.GetClasses;

namespace SchoolAttendance.API.Controllers.v1;

[Authorize]
[Route("api/v1/classes")]
public sealed class ClassesController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetClassesQuery query, CancellationToken ct)
    {
        var result = await Mediator.Send(query, ct);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}", Name = "GetClassById")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await Mediator.Send(new GetClassByIdQuery(id), ct);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> Create([FromBody] CreateClassRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new CreateClassCommand(
            request.Name,
            request.Code,
            request.TeacherId,
            request.AcademicYear,
            request.Semester,
            request.Room,
            request.Schedule), ct);

        return CreatedResponse(result, "GetClassById", new { id = result.Id }, "Class created successfully.");
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClassRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new UpdateClassCommand(
            id,
            request.Name,
            request.TeacherId,
            request.Room,
            request.Schedule), ct);

        return OkResponse(result, "Class updated successfully.");
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new DeleteClassCommand(id), ct);
        return NoContentResponse();
    }

    [HttpPost("{id:guid}/students")]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> EnrollStudent(Guid id, [FromBody] EnrollStudentRequest request, CancellationToken ct)
    {
        await Mediator.Send(new EnrollStudentCommand(id, request.StudentId), ct);
        return NoContentResponse();
    }

    [HttpDelete("{id:guid}/students/{studentId:guid}")]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> UnenrollStudent(Guid id, Guid studentId, CancellationToken ct)
    {
        await Mediator.Send(new UnenrollStudentCommand(id, studentId), ct);
        return NoContentResponse();
    }
}
