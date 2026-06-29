using SchoolAttendance.Application.Common.Behaviors;

namespace SchoolAttendance.Application.Features.Classes.Commands.DeleteClass;

public sealed record DeleteClassCommand(Guid Id) : ICommand;
