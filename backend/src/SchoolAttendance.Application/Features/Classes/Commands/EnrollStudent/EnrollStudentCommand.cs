using SchoolAttendance.Application.Common.Behaviors;

namespace SchoolAttendance.Application.Features.Classes.Commands.EnrollStudent;

public sealed record EnrollStudentCommand(Guid ClassId, Guid StudentId) : ICommand;
