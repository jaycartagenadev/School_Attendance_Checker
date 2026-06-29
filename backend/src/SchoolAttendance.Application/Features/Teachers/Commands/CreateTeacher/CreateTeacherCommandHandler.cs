using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Teachers;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Enums;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Domain.Services;

namespace SchoolAttendance.Application.Features.Teachers.Commands.CreateTeacher;

public sealed class CreateTeacherCommandHandler : IRequestHandler<CreateTeacherCommand, TeacherDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;

    public CreateTeacherCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<TeacherDto> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
    {
        if (!await _unitOfWork.Teachers.IsEmployeeNumberUniqueAsync(request.EmployeeNumber, cancellationToken))
            throw new ConflictException($"Employee number '{request.EmployeeNumber}' already exists.");

        User user;
        if (request.UserId.HasValue)
        {
            user = await _unitOfWork.Users.GetByIdAsync(request.UserId.Value, cancellationToken)
                ?? throw new NotFoundException(nameof(User), request.UserId.Value);

            var existingTeacher = await _unitOfWork.Teachers.GetByUserIdAsync(user.Id, cancellationToken);
            if (existingTeacher is not null)
                throw new ConflictException($"User '{user.Id}' is already linked to a teacher record.");
        }
        else
        {
            if (!await _unitOfWork.Users.IsEmailUniqueAsync(request.Email, cancellationToken))
                throw new ConflictException($"Email '{request.Email}' is already in use.");

            user = User.Create(
                request.FirstName,
                request.LastName,
                request.Email,
                _passwordHasher.Hash(request.Password),
                UserRole.Teacher);

            _unitOfWork.Users.Add(user);
        }

        user.UpdateProfile(request.FirstName, request.LastName);

        var teacher = Teacher.Create(
            user.Id,
            request.EmployeeNumber,
            request.Department,
            request.HireDate,
            request.Specialization);

        _unitOfWork.Teachers.Add(teacher);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdTeacher = await _unitOfWork.Teachers.GetByIdAsync(teacher.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Teacher), teacher.Id);

        return _mapper.Map<TeacherDto>(createdTeacher);
    }
}
