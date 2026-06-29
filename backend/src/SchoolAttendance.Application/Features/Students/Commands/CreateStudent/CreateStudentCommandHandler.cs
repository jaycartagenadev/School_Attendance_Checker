using AutoMapper;
using MediatR;
using SchoolAttendance.Application.Contracts.Students;
using SchoolAttendance.Domain.Entities;
using SchoolAttendance.Domain.Enums;
using SchoolAttendance.Domain.Exceptions;
using SchoolAttendance.Domain.Repositories;
using SchoolAttendance.Domain.Services;

namespace SchoolAttendance.Application.Features.Students.Commands.CreateStudent;

public sealed class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, StudentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;

    public CreateStudentCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<StudentDto> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        if (!await _unitOfWork.Students.IsStudentNumberUniqueAsync(request.StudentNumber, cancellationToken))
            throw new ConflictException($"Student number '{request.StudentNumber}' already exists.");

        if (!await _unitOfWork.Users.IsEmailUniqueAsync(request.Email, cancellationToken))
            throw new ConflictException($"Email '{request.Email}' is already in use.");

        var user = User.Create(
            request.FirstName,
            request.LastName,
            request.Email,
            _passwordHasher.Hash(request.Password),
            UserRole.Student);

        var student = Student.Create(
            user.Id,
            request.StudentNumber,
            request.DateOfBirth,
            request.Gender,
            request.GuardianName,
            request.GuardianContact);

        student.Update(
            request.DateOfBirth,
            request.Gender,
            request.GradeLevel,
            request.Section,
            request.Address,
            request.GuardianName,
            request.GuardianContact);

        _unitOfWork.Users.Add(user);
        _unitOfWork.Students.Add(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdStudent = await _unitOfWork.Students.GetByIdAsync(student.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Student), student.Id);

        return _mapper.Map<StudentDto>(createdStudent);
    }
}
