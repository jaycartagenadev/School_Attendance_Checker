namespace SchoolAttendance.Application.Common.Models;

/// <summary>
/// Standard API response envelope used by all endpoints.
/// </summary>
public sealed record ApiResponse<T>(bool Success, string Message, T? Data, IReadOnlyList<string>? Errors = null)
{
    public static ApiResponse<T> Ok(T data, string message = "Success") =>
        new(true, message, data);

    public static ApiResponse<T> Fail(string message, IReadOnlyList<string>? errors = null) =>
        new(false, message, default, errors);

    public static ApiResponse<T> Created(T data, string message = "Created successfully") =>
        new(true, message, data);
}

/// <summary>
/// Non-generic variant for operations that return no data.
/// </summary>
public sealed record ApiResponse(bool Success, string Message, IReadOnlyList<string>? Errors = null)
{
    public static ApiResponse Ok(string message = "Success") => new(true, message);
    public static ApiResponse Fail(string message, IReadOnlyList<string>? errors = null) => new(false, message, errors);
}
