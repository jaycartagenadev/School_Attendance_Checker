using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Attendance.Commands.UpdateAttendance;

public sealed class UpdateAttendanceCommandHandler : IRequestHandler<UpdateAttendanceCommand, AttendanceDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateAttendanceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AttendanceDto> Handle(UpdateAttendanceCommand request, CancellationToken cancellationToken)
    {
        var attendance = await _unitOfWork.Attendances.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Attendance), request.Id);

        attendance.Update(request.Status, request.Remarks);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updatedAttendance = await _unitOfWork.Attendances.GetByIdAsync(attendance.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Attendance), request.Id);

        return _mapper.Map<AttendanceDto>(updatedAttendance);
    }
}
