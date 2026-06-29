using SchoolAttendance.Application.Common.Behaviors;

namespace SchoolAttendance.Application.Features.Classes.Commands.UnenrollStudent;

public sealed record UnenrollStudentCommand(Guid ClassId, Guid StudentId) : ICommand;
