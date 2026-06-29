using SchoolAttendance.Application.Common.Behaviors;

namespace SchoolAttendance.Application.Features.Teachers.Commands.DeleteTeacher;

public sealed record DeleteTeacherCommand(Guid Id) : ICommand;
