using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Classes;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Classes.Commands.CreateClass;

public sealed class CreateClassCommandHandler : IRequestHandler<CreateClassCommand, ClassDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateClassCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ClassDto> Handle(CreateClassCommand request, CancellationToken cancellationToken)
    {
        if (await _unitOfWork.Classes.GetByCodeAsync(request.Code, cancellationToken) is not null)
            throw new ConflictException($"Class code '{request.Code}' already exists.");

        _ = await _unitOfWork.Teachers.GetByIdAsync(request.TeacherId, cancellationToken)
            ?? throw new NotFoundException(nameof(Teacher), request.TeacherId);

        var @class = Class.Create(
            request.Name,
            request.Code,
            request.TeacherId,
            request.AcademicYear,
            request.Semester,
            request.Room,
            request.Schedule);

        _unitOfWork.Classes.Add(@class);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdClass = await _unitOfWork.Classes.GetByIdAsync(@class.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), @class.Id);

        return _mapper.Map<ClassDto>(createdClass);
    }
}
