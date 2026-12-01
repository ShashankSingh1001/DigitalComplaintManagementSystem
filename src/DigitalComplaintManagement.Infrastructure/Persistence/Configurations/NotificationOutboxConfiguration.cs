
using DigitalComplaintManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class NotificationOutboxConfiguration
    : IEntityTypeConfiguration<NotificationOutbox>
{
    public void Configure(
        EntityTypeBuilder<NotificationOutbox> builder)
    {
        builder.ToTable("NotificationOutbox", table =>
        {
            table.HasCheckConstraint(
                "CK_NotificationOutbox_AttemptCount",
                "[AttemptCount] >= 0");
        });

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedNever();

        builder.Property(o => o.EventType)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(o => o.PayloadJson)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(o => o.OccurredAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.Property(o => o.ProcessedAtUtc)
            .HasColumnType("datetime2(3)");

        builder.Property(o => o.AttemptCount)
            .IsRequired();

        builder.Property(o => o.LastError)
            .HasMaxLength(2000);

        builder.HasIndex(o => new
        {
            o.ProcessedAtUtc,
            o.OccurredAtUtc
        });
    }
}
