using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Classes;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Classes.Commands.UpdateClass;

public sealed class UpdateClassCommandHandler : IRequestHandler<UpdateClassCommand, ClassDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateClassCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ClassDto> Handle(UpdateClassCommand request, CancellationToken cancellationToken)
    {
        var @class = await _unitOfWork.Classes.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), request.Id);

        _ = await _unitOfWork.Teachers.GetByIdAsync(request.TeacherId, cancellationToken)
            ?? throw new NotFoundException(nameof(Teacher), request.TeacherId);

        @class.Update(request.Name, request.Room, request.Schedule);
        @class.AssignTeacher(request.TeacherId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedClass = await _unitOfWork.Classes.GetByIdAsync(@class.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), request.Id);

        return _mapper.Map<ClassDto>(updatedClass);
    }
}
