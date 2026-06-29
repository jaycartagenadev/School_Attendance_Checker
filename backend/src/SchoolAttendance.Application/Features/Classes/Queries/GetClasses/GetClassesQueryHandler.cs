using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Common.Models;
using SchoolAttendance.Application.Contracts.Classes;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Classes.Queries.GetClasses;

public sealed class GetClassesQueryHandler : IRequestHandler<GetClassesQuery, PagedResult<ClassDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetClassesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ClassDto>> Handle(GetClassesQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Classes.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.Search,
            cancellationToken);

        return new PagedResult<ClassDto>(
            _mapper.Map<IReadOnlyList<ClassDto>>(items),
            request.Page,
            request.PageSize,
            totalCount);
    }
}
