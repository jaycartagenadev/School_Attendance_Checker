using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Attendance.Queries.GetAttendanceByClass;

public sealed class GetAttendanceByClassQueryHandler : IRequestHandler<GetAttendanceByClassQuery, PagedResult<AttendanceDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAttendanceByClassQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<AttendanceDto>> Handle(GetAttendanceByClassQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Attendances.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.ClassId,
            null,
            request.Date,
            cancellationToken);

        return new PagedResult<AttendanceDto>(
            _mapper.Map<IReadOnlyList<AttendanceDto>>(items),
            request.Page,
            request.PageSize,
            totalCount);
    }
}
