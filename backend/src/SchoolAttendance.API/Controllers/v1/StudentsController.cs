using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolAttendance.Application.Contracts.Students;
using SchoolAttendance.Application.Features.Students.Commands.CreateStudent;
using SchoolAttendance.Application.Features.Students.Commands.DeleteStudent;
using SchoolAttendance.Application.Features.Students.Commands.UpdateStudent;
using SchoolAttendance.Application.Features.Students.Queries.GetStudentById;
using SchoolAttendance.Application.Features.Students.Queries.GetStudents;

namespace SchoolAttendance.API.Controllers.v1;

[Authorize]
[Route("api/v1/students")]
public sealed class StudentsController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetStudentsQuery query, CancellationToken ct)
    {
        var result = await Mediator.Send(query, ct);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}", Name = "GetStudentById")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await Mediator.Send(new GetStudentByIdQuery(id), ct);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> Create([FromBody] CreateStudentRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new CreateStudentCommand(
            request.FirstName,
            request.LastName,
            request.MiddleName,
            request.Email,
            request.Password,
            request.StudentNumber,
            request.DateOfBirth,
            request.Gender,
            request.GradeLevel,
            request.Section,
            request.Address,
            request.GuardianName,
            request.GuardianContact), ct);

        return CreatedResponse(result, "GetStudentById", new { id = result.Id }, "Student created successfully.");
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Teacher")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new UpdateStudentCommand(
            id,
            request.FirstName,
            request.LastName,
            request.MiddleName,
            request.DateOfBirth,
            request.Gender,
            request.GradeLevel,
            request.Section,
            request.Address,
            request.GuardianName,
            request.GuardianContact), ct);

        return OkResponse(result, "Student updated successfully.");
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new DeleteStudentCommand(id), ct);
        return NoContentResponse();
    }
}
