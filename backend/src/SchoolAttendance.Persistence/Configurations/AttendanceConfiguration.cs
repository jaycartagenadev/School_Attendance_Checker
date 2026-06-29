using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Persistence.Configurations;

internal sealed class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("attendances");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.ClassId).HasColumnName("class_id");
        builder.Property(a => a.StudentId).HasColumnName("student_id");
        builder.Property(a => a.Date).HasColumnName("date");
        builder.Property(a => a.Status).HasColumnName("status").HasConversion<int>().IsRequired();
        builder.Property(a => a.Remarks).HasColumnName("remarks").HasMaxLength(1000);
        builder.Property(a => a.CheckInTime).HasColumnName("check_in_time");
        builder.Property(a => a.CreatedAt).HasColumnName("created_at");
        builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");
        builder.Property(a => a.CreatedBy).HasColumnName("created_by").HasMaxLength(100);
        builder.Property(a => a.UpdatedBy).HasColumnName("updated_by").HasMaxLength(100);
        builder.Property(a => a.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        builder.Property(a => a.DeletedAt).HasColumnName("deleted_at");
        builder.Property(a => a.DeletedBy).HasColumnName("deleted_by").HasMaxLength(100);

        builder.HasOne(a => a.Class)
            .WithMany(c => c.Attendances)
            .HasForeignKey(a => a.ClassId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Student)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique constraint: one record per student per class per day
        builder.HasIndex(a => new { a.ClassId, a.StudentId, a.Date })
            .IsUnique()
            .HasDatabaseName("ix_attendances_class_student_date");
        builder.HasIndex(a => a.Date).HasDatabaseName("ix_attendances_date");
        builder.Ignore(a => a.DomainEvents);
    }
}
