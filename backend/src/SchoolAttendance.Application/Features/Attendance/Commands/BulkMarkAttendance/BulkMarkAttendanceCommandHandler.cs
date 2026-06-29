using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;
using DomainAttendance = SchoolAttendance.Domain.Entities.Attendance;

namespace SchoolAttendance.Application.Features.Attendance.Commands.BulkMarkAttendance;

public sealed class BulkMarkAttendanceCommandHandler : IRequestHandler<BulkMarkAttendanceCommand, IReadOnlyList<AttendanceDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public BulkMarkAttendanceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AttendanceDto>> Handle(BulkMarkAttendanceCommand request, CancellationToken cancellationToken)
    {
        var @class = await _unitOfWork.Classes.GetWithStudentsAsync(request.ClassId, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), request.ClassId);

        var duplicateStudentIds = request.Items
            .GroupBy(x => x.StudentId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToArray();

        if (duplicateStudentIds.Length > 0)
            throw new ConflictException("Duplicate students were provided in the attendance payload.");

        var attendances = new List<DomainAttendance>();
        foreach (var item in request.Items)
        {
            if (!@class.ClassStudents.Any(cs => cs.StudentId == item.StudentId && cs.IsActive))
                throw new ForbiddenException($"Student '{item.StudentId}' is not enrolled in this class.");

            if (await _unitOfWork.Attendances.GetByClassStudentDateAsync(
                    request.ClassId,
                    item.StudentId,
                    request.Date,
                    cancellationToken) is not null)
            {
                throw new ConflictException($"Attendance already exists for student '{item.StudentId}'.");
            }

            var attendance = DomainAttendance.Create(
                request.ClassId,
                item.StudentId,
                request.Date,
                item.Status,
                item.Remarks);

            _unitOfWork.Attendances.Add(attendance);
            attendances.Add(attendance);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var results = new List<AttendanceDto>(attendances.Count);
        foreach (var attendance in attendances)
        {
            var createdAttendance = await _unitOfWork.Attendances.GetByIdAsync(attendance.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Attendance), attendance.Id);

            results.Add(_mapper.Map<AttendanceDto>(createdAttendance));
        }

        return results;
    }
}
