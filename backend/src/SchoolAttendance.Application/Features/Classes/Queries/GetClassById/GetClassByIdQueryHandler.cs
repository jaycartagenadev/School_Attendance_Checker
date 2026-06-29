using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Classes;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;

namespace SchoolAttendance.Application.Features.Classes.Queries.GetClassById;

public sealed class GetClassByIdQueryHandler : IRequestHandler<GetClassByIdQuery, ClassDetailDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetClassByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ClassDetailDto> Handle(GetClassByIdQuery request, CancellationToken cancellationToken)
    {
        var @class = await _unitOfWork.Classes.GetWithStudentsAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Class), request.Id);

        return _mapper.Map<ClassDetailDto>(@class);
    }
}
