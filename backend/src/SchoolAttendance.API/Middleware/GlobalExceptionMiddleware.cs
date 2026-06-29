using System.Net;
using System.Text.Json;
using FluentValidation;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Domain.Exceptions;

namespace SchoolAttendance.API.Middleware;

/// <summary>
/// Global exception handler. Converts domain and validation exceptions into consistent
/// ApiResponse JSON without leaking stack traces to the client.
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException ve => (
                HttpStatusCode.BadRequest,
                "Validation failed.",
                ve.Errors.Select(e => e.ErrorMessage).Distinct().ToList()),

            NotFoundException nfe => (
                HttpStatusCode.NotFound,
                nfe.Message,
                (IList<string>)[]),

            ConflictException ce => (
                HttpStatusCode.Conflict,
                ce.Message,
                (IList<string>)[]),

            UnauthorizedException ue => (
                HttpStatusCode.Unauthorized,
                ue.Message,
                (IList<string>)[]),

            ForbiddenException fe => (
                HttpStatusCode.Forbidden,
                fe.Message,
                (IList<string>)[]),

            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred.",
                (IList<string>)[])
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
        else
            _logger.LogWarning(exception, "{ExceptionType} for {Method} {Path}", exception.GetType().Name, context.Request.Method, context.Request.Path);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse<object>.Fail(message, errors.Count > 0 ? errors.AsReadOnly() : null);
        var json = JsonSerializer.Serialize(response, _jsonOptions);
        await context.Response.WriteAsync(json);
    }
}
