namespace SchoolAttendance.Domain.Exceptions;

public sealed class NotFoundException : DomainException
{
    public NotFoundException(string entityName, Guid id)
        : base($"{entityName} with Id '{id}' was not found.") { }

    public NotFoundException(string entityName, string key)
        : base($"{entityName} with key '{key}' was not found.") { }
}
