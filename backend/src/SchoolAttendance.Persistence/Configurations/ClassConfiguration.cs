using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Persistence.Configurations;

internal sealed class ClassConfiguration : IEntityTypeConfiguration<Class>
{
    public void Configure(EntityTypeBuilder<Class> builder)
    {
        builder.ToTable("classes");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(c => c.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
        builder.Property(c => c.TeacherId).HasColumnName("teacher_id");
        builder.Property(c => c.AcademicYear).HasColumnName("academic_year");
        builder.Property(c => c.Semester).HasColumnName("semester").HasMaxLength(50).IsRequired();
        builder.Property(c => c.Room).HasColumnName("room").HasMaxLength(100);
        builder.Property(c => c.Schedule).HasColumnName("schedule").HasMaxLength(200);
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
        builder.Property(c => c.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        builder.Property(c => c.DeletedAt).HasColumnName("deleted_at");
        builder.Property(c => c.DeletedBy).HasColumnName("deleted_by").HasMaxLength(100);

        builder.HasOne(c => c.Teacher)
            .WithMany(t => t.Classes)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.Code).IsUnique().HasDatabaseName("ix_classes_code");
        builder.HasIndex(c => c.TeacherId).HasDatabaseName("ix_classes_teacher_id");
        builder.Ignore(c => c.DomainEvents);
    }
}
