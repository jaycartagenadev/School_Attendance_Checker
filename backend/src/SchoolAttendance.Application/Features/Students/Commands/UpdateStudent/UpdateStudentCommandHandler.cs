using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Students;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Students.Commands.UpdateStudent;

public sealed class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, StudentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateStudentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<StudentDto> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Student), request.Id);

        student.User.UpdateProfile(request.FirstName, request.LastName);
        student.Update(
            request.DateOfBirth,
            request.Gender,
            request.GradeLevel,
            request.Section,
            request.Address,
            request.GuardianName,
            request.GuardianContact);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedStudent = await _unitOfWork.Students.GetByIdAsync(student.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Student), request.Id);

        return _mapper.Map<StudentDto>(updatedStudent);
    }
}
