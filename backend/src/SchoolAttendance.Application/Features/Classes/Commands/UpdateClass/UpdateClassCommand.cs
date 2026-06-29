using SchoolAttendance.Application.Common.Behaviors;
using SchoolAttendance.Application.Contracts.Classes;

namespace SchoolAttendance.Application.Features.Classes.Commands.UpdateClass;

public sealed record UpdateClassCommand(
    Guid Id,
    string Name,
    Guid TeacherId,
    string? Room,
    string? Schedule) : ICommand<ClassDto>;
