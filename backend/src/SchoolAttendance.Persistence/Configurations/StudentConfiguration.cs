using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Persistence.Configurations;

internal sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("students");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.UserId).HasColumnName("user_id");
        builder.Property(s => s.StudentNumber).HasColumnName("student_number").HasMaxLength(50).IsRequired();
        builder.Property(s => s.DateOfBirth).HasColumnName("date_of_birth");
        builder.Property(s => s.Gender).HasColumnName("gender").HasConversion<int>();
        builder.Property(s => s.GradeLevel).HasColumnName("grade_level");
        builder.Property(s => s.Section).HasColumnName("section").HasMaxLength(50);
        builder.Property(s => s.Address).HasColumnName("address").HasMaxLength(500);
        builder.Property(s => s.GuardianName).HasColumnName("guardian_name").HasMaxLength(200);
        builder.Property(s => s.GuardianContact).HasColumnName("guardian_contact").HasMaxLength(100);
        builder.Property(s => s.CreatedAt).HasColumnName("created_at");
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");
        builder.Property(s => s.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        builder.Property(s => s.DeletedAt).HasColumnName("deleted_at");
        builder.Property(s => s.DeletedBy).HasColumnName("deleted_by").HasMaxLength(100);

        builder.HasOne(s => s.User).WithOne()
            .HasForeignKey<Student>(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => s.StudentNumber).IsUnique().HasDatabaseName("ix_students_student_number");
        builder.HasIndex(s => s.UserId).HasDatabaseName("ix_students_user_id");
        builder.Ignore(s => s.DomainEvents);
    }
}
