using SchoolAttendance.Application.Common.Behaviors;

namespace SchoolAttendance.Application.Features.Students.Commands.DeleteStudent;

public sealed record DeleteStudentCommand(Guid Id) : ICommand;
