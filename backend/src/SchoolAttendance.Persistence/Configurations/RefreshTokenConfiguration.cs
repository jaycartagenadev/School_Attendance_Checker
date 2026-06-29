using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolAttendance.Domain.Entities;

namespace SchoolAttendance.Persistence.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.UserId).HasColumnName("user_id");
        builder.Property(r => r.Token).HasColumnName("token").HasMaxLength(500).IsRequired();
        builder.Property(r => r.ExpiresAt).HasColumnName("expires_at");
        builder.Property(r => r.IsRevoked).HasColumnName("is_revoked").HasDefaultValue(false);
        builder.Property(r => r.RevokedAt).HasColumnName("revoked_at");
        builder.Property(r => r.ReplacedByToken).HasColumnName("replaced_by_token").HasMaxLength(500);
        builder.Property(r => r.CreatedByIp).HasColumnName("created_by_ip").HasMaxLength(50);
        builder.Property(r => r.RevokedByIp).HasColumnName("revoked_by_ip").HasMaxLength(50);
        builder.Property(r => r.CreatedAt).HasColumnName("created_at");
        builder.Property(r => r.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
        builder.Property(r => r.DeletedAt).HasColumnName("deleted_at");
        builder.Property(r => r.DeletedBy).HasColumnName("deleted_by").HasMaxLength(100);

        builder.HasIndex(r => r.Token).HasDatabaseName("ix_refresh_tokens_token");
        builder.HasIndex(r => r.UserId).HasDatabaseName("ix_refresh_tokens_user_id");
        builder.Ignore(r => r.DomainEvents);
    }
}
