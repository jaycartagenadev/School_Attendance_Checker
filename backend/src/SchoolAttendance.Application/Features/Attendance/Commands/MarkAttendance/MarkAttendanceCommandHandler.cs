using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;
using DomainAttendance = SchoolAttendance.Domain.Entities.Attendance;

namespace SchoolAttendance.Application.Features.Attendance.Commands.MarkAttendance;

public sealed class MarkAttendanceCommandHandler : IRequestHandler<MarkAttendanceCommand, AttendanceDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MarkAttendanceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AttendanceDto> Handle(MarkAttendanceCommand request, CancellationToken cancellationToken)
    {
        var @class = await _unitOfWork.Classes.GetWithStudentsAsync(request.ClassId, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), request.ClassId);

        if (!@class.ClassStudents.Any(cs => cs.StudentId == request.StudentId && cs.IsActive))
            throw new ForbiddenException("Student is not enrolled in this class.");

        if (await _unitOfWork.Attendances.GetByClassStudentDateAsync(
                request.ClassId,
                request.StudentId,
                request.Date,
                cancellationToken) is not null)
        {
            throw new ConflictException("Attendance has already been marked for this student.");
        }

        var attendance = DomainAttendance.Create(
            request.ClassId,
            request.StudentId,
            request.Date,
            request.Status,
            request.Remarks);

        _unitOfWork.Attendances.Add(attendance);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdAttendance = await _unitOfWork.Attendances.GetByIdAsync(attendance.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Attendance), attendance.Id);

        return _mapper.Map<AttendanceDto>(createdAttendance);
    }
}
