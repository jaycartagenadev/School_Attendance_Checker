using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Students;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Students.Queries.GetStudents;

public sealed class GetStudentsQueryHandler : IRequestHandler<GetStudentsQuery, PagedResult<StudentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetStudentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<StudentDto>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Students.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.Search,
            cancellationToken);

        return new PagedResult<StudentDto>(
            _mapper.Map<IReadOnlyList<StudentDto>>(items),
            request.Page,
            request.PageSize,
            totalCount);
    }
}
