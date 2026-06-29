using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolAttendance.Application.Common.Models;

namespace SchoolAttendance.API.Controllers;

/// <summary>
/// Base API controller providing common response helpers and MediatR access.
/// All controllers inherit from this to ensure consistent response formatting.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected IActionResult OkResponse<T>(T data, string message = "Success") =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected IActionResult CreatedResponse<T>(T data, string routeName, object routeValues, string message = "Created successfully") =>
        CreatedAtRoute(routeName, routeValues, ApiResponse<T>.Created(data, message));

    protected IActionResult NoContentResponse() => NoContent();
}
