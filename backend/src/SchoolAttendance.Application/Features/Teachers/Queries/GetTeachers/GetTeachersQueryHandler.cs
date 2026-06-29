using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Teachers;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Teachers.Queries.GetTeachers;

public sealed class GetTeachersQueryHandler : IRequestHandler<GetTeachersQuery, PagedResult<TeacherDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetTeachersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<TeacherDto>> Handle(GetTeachersQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Teachers.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.Search,
            cancellationToken);

        return new PagedResult<TeacherDto>(
            _mapper.Map<IReadOnlyList<TeacherDto>>(items),
            request.Page,
            request.PageSize,
            totalCount);
    }
}
