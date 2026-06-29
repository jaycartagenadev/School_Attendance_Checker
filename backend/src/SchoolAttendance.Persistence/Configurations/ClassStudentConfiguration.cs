using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Persistence.Configurations;

internal sealed class ClassStudentConfiguration : IEntityTypeConfiguration<ClassStudent>
{
    public void Configure(EntityTypeBuilder<ClassStudent> builder)
    {
        builder.ToTable("class_students");
        builder.HasKey(cs => cs.Id);

        builder.Property(cs => cs.Id).HasColumnName("id");
        builder.Property(cs => cs.ClassId).HasColumnName("class_id");
        builder.Property(cs => cs.StudentId).HasColumnName("student_id");
        builder.Property(cs => cs.EnrolledAt).HasColumnName("enrolled_at");
        builder.Property(cs => cs.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(cs => cs.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        builder.Property(cs => cs.DeletedAt).HasColumnName("deleted_at");
        builder.Property(cs => cs.DeletedBy).HasColumnName("deleted_by").HasMaxLength(100);

        builder.HasOne(cs => cs.Class)
            .WithMany(c => c.ClassStudents)
            .HasForeignKey(cs => cs.ClassId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cs => cs.Student)
            .WithMany(s => s.ClassStudents)
            .HasForeignKey(cs => cs.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(cs => new { cs.ClassId, cs.StudentId })
            .IsUnique()
            .HasDatabaseName("ix_class_students_class_student");
        builder.Ignore(cs => cs.DomainEvents);
    }
}
