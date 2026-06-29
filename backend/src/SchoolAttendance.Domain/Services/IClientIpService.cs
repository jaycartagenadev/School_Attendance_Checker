namespace SchoolAttendance.Domain.Services;

/// <summary>Abstraction for retrieving the current HTTP client's IP address.</summary>
public interface IClientIpService
{
    string GetClientIp();
}
