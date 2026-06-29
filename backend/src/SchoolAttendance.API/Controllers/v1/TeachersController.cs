using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolAttendance.Application.Contracts.Teachers;
using SchoolAttendance.Application.Features.Teachers.Commands.CreateTeacher;
using SchoolAttendance.Application.Features.Teachers.Commands.DeleteTeacher;
using SchoolAttendance.Application.Features.Teachers.Commands.UpdateTeacher;
using SchoolAttendance.Application.Features.Teachers.Queries.GetTeacherById;
using SchoolAttendance.Application.Features.Teachers.Queries.GetTeachers;

namespace SchoolAttendance.API.Controllers.v1;

[Authorize]
[Route("api/v1/teachers")]
public sealed class TeachersController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetTeachersQuery query, CancellationToken ct)
    {
        var result = await Mediator.Send(query, ct);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}", Name = "GetTeacherById")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await Mediator.Send(new GetTeacherByIdQuery(id), ct);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> Create([FromBody] CreateTeacherRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new CreateTeacherCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.EmployeeNumber,
            request.Department,
            request.HireDate,
            request.Specialization,
            request.UserId), ct);

        return CreatedResponse(result, "GetTeacherById", new { id = result.Id }, "Teacher created successfully.");
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTeacherRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new UpdateTeacherCommand(
            id,
            request.FirstName,
            request.LastName,
            request.Department,
            request.Specialization), ct);

        return OkResponse(result, "Teacher updated successfully.");
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new DeleteTeacherCommand(id), ct);
        return NoContentResponse();
    }
}
