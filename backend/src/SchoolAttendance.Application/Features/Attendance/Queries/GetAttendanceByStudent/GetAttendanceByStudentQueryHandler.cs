using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Attendance.Queries.GetAttendanceByStudent;

public sealed class GetAttendanceByStudentQueryHandler : IRequestHandler<GetAttendanceByStudentQuery, PagedResult<AttendanceDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAttendanceByStudentQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<AttendanceDto>> Handle(GetAttendanceByStudentQuery request, CancellationToken cancellationToken)
    {
        var records = await _unitOfWork.Attendances.GetByStudentAsync(
            request.StudentId,
            request.From,
            request.To,
            cancellationToken);

        var totalCount = records.Count;
        var pageItems = records
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PagedResult<AttendanceDto>(
            _mapper.Map<IReadOnlyList<AttendanceDto>>(pageItems),
            request.Page,
            request.PageSize,
            totalCount);
    }
}
