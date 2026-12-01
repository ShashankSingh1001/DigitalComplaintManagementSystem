
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Domain.Enums;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class NotificationConfiguration
    : IEntityTypeConfiguration<Notification>
{
    public void Configure(
        EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications", table =>
        {
            table.HasCheckConstraint(
                "CK_Notifications_Type",
                "[Type] BETWEEN 1 AND 5");
        });

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id)
            .ValueGeneratedNever();

        builder.Property(n => n.Type)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(n => n.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(n => n.Message)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(n => n.IsRead)
            .IsRequired();

        builder.Property(n => n.CreatedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.Property(n => n.ReadAtUtc)
            .HasColumnType("datetime2(3)");

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(n => n.RecipientUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Complaint>()
            .WithMany()
            .HasForeignKey(n => n.RelatedComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(n => new
        {
            n.RecipientUserId,
            n.IsRead,
            n.CreatedAtUtc
        });
    }
}
