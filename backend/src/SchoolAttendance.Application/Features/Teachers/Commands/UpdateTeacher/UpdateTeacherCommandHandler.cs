using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Teachers;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Teachers.Commands.UpdateTeacher;

public sealed class UpdateTeacherCommandHandler : IRequestHandler<UpdateTeacherCommand, TeacherDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateTeacherCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TeacherDto> Handle(UpdateTeacherCommand request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Teacher), request.Id);

        teacher.User.UpdateProfile(request.FirstName, request.LastName);
        teacher.Update(request.Department, request.Specialization);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedTeacher = await _unitOfWork.Teachers.GetByIdAsync(teacher.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Teacher), request.Id);

        return _mapper.Map<TeacherDto>(updatedTeacher);
    }
}
