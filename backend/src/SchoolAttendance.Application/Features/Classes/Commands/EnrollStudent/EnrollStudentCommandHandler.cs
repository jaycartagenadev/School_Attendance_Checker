using MediatR;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Classes.Commands.EnrollStudent;

public sealed class EnrollStudentCommandHandler : IRequestHandler<EnrollStudentCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public EnrollStudentCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
    {
        var @class = await _unitOfWork.Classes.GetWithStudentsAsync(request.ClassId, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), request.ClassId);

        _ = await _unitOfWork.Students.GetByIdAsync(request.StudentId, cancellationToken)
            ?? throw new NotFoundException(nameof(Student), request.StudentId);

        if (@class.ClassStudents.Any(cs => cs.StudentId == request.StudentId && cs.IsActive))
            throw new ConflictException("Student is already enrolled in this class.");

        @class.EnrollStudent(request.StudentId);
    }
}
