using Microsoft.AspNetCore.Http;
using SchoolAttendance.Domain.Services;

namespace SchoolAttendance.Infrastructure.Services;

/// <summary>
/// Extracts the real client IP from the X-Forwarded-For header (reverse proxy aware).
/// </summary>
public sealed class ClientIpService : IClientIpService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ClientIpService(IHttpContextAccessor httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    public string GetClientIp()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context is null) return "unknown";

        var forwarded = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwarded))
            return forwarded.Split(',')[0].Trim();

        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
