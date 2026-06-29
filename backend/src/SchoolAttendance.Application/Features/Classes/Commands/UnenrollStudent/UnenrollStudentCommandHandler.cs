using MediatR;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Classes.Commands.UnenrollStudent;

public sealed class UnenrollStudentCommandHandler : IRequestHandler<UnenrollStudentCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UnenrollStudentCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task Handle(UnenrollStudentCommand request, CancellationToken cancellationToken)
    {
        var @class = await _unitOfWork.Classes.GetWithStudentsAsync(request.ClassId, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), request.ClassId);

        if (!@class.ClassStudents.Any(cs => cs.StudentId == request.StudentId && cs.IsActive))
            throw new ConflictException("Student is not enrolled in this class.");

        @class.RemoveStudent(request.StudentId);
    }
}
