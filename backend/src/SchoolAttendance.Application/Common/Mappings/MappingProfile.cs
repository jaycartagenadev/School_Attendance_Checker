using AutoMapper;
using SchoolAttendance.Application.Contracts.Auth;
using SchoolAttendance.Application.Contracts.Students;
using SchoolAttendance.Application.Contracts.Teachers;
using SchoolAttendance.Application.Contracts.Classes;
using AttendanceContracts = SchoolAttendance.Application.Contracts.Attendance;
using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Application.Common.Mappings;

/// <summary>
/// AutoMapper profile registering all entity-to-DTO mappings for the application layer.
/// </summary>
public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Value))
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName));

        CreateMap<Student, StudentDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.User.FullName))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.User.Email.Value))
            .ForMember(d => d.ProfilePhotoUrl, o => o.MapFrom(s => s.User.ProfilePhotoUrl));

        CreateMap<Teacher, TeacherDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.User.FullName))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.User.Email.Value))
            .ForMember(d => d.ProfilePhotoUrl, o => o.MapFrom(s => s.User.ProfilePhotoUrl));

        CreateMap<Class, ClassDto>()
            .ForMember(d => d.TeacherName, o => o.MapFrom(s => s.Teacher.User.FullName))
            .ForMember(d => d.StudentCount, o => o.MapFrom(s => s.ClassStudents.Count(cs => cs.IsActive)));

        CreateMap<Class, ClassDetailDto>()
            .ForMember(d => d.TeacherName, o => o.MapFrom(s => s.Teacher.User.FullName))
            .ForMember(d => d.Students, o => o.MapFrom(s => s.ClassStudents
                .Where(cs => cs.IsActive)
                .Select(cs => cs.Student)));

        CreateMap<Attendance, AttendanceContracts.AttendanceDto>()
            .ForMember(d => d.StudentName, o => o.MapFrom(s => s.Student.User.FullName))
            .ForMember(d => d.StudentNumber, o => o.MapFrom(s => s.Student.StudentNumber))
            .ForMember(d => d.ClassName, o => o.MapFrom(s => s.Class.Name));
    }
}
