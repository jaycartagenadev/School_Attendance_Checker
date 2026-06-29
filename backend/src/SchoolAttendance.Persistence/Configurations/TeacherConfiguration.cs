using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Persistence.Configurations;

internal sealed class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("teachers");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.UserId).HasColumnName("user_id");
        builder.Property(t => t.EmployeeNumber).HasColumnName("employee_number").HasMaxLength(50).IsRequired();
        builder.Property(t => t.Department).HasColumnName("department").HasMaxLength(200).IsRequired();
        builder.Property(t => t.HireDate).HasColumnName("hire_date");
        builder.Property(t => t.Specialization).HasColumnName("specialization").HasMaxLength(200);
        builder.Property(t => t.CreatedAt).HasColumnName("created_at");
        builder.Property(t => t.UpdatedAt).HasColumnName("updated_at");
        builder.Property(t => t.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        builder.Property(t => t.DeletedAt).HasColumnName("deleted_at");
        builder.Property(t => t.DeletedBy).HasColumnName("deleted_by").HasMaxLength(100);

        builder.HasOne(t => t.User).WithOne()
            .HasForeignKey<Teacher>(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => t.EmployeeNumber).IsUnique().HasDatabaseName("ix_teachers_employee_number");
        builder.HasIndex(t => t.UserId).HasDatabaseName("ix_teachers_user_id");
        builder.Ignore(t => t.DomainEvents);
    }
}
