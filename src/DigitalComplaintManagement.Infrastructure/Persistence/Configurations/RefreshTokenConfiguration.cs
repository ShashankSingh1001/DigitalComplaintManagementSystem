
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration
    : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(
        EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens", table =>
        {
            table.HasCheckConstraint(
                "CK_RefreshTokens_Expiration",
                "[ExpiresAtUtc] > [CreatedAtUtc]");

            table.HasCheckConstraint(
                "CK_RefreshTokens_Revocation",
                "[RevokedAtUtc] IS NULL OR " +
                "[RevokedAtUtc] >= [CreatedAtUtc]");
        });

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedNever();

        builder.Property(t => t.TokenHash)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(t => t.CreatedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.Property(t => t.ExpiresAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.Property(t => t.RevokedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsConcurrencyToken();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<RefreshToken>()
            .WithMany()
            .HasForeignKey(t => t.ReplacedByTokenId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => t.TokenHash)
            .IsUnique();

        builder.HasIndex(t => new
        {
            t.UserId,
            t.ExpiresAtUtc
        });
    }
}
