
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class ComplaintStatusHistoryConfiguration
    : IEntityTypeConfiguration<ComplaintStatusHistory>
{
    public void Configure(
        EntityTypeBuilder<ComplaintStatusHistory> builder)
    {
        builder.ToTable("ComplaintStatusHistories", table =>
        {
            table.HasCheckConstraint(
                "CK_ComplaintStatusHistories_FromStatus",
                "[FromStatus] IS NULL OR " +
                "[FromStatus] BETWEEN 1 AND 5");

            table.HasCheckConstraint(
                "CK_ComplaintStatusHistories_ToStatus",
                "[ToStatus] BETWEEN 1 AND 5");

            table.HasCheckConstraint(
                "CK_ComplaintStatusHistories_StatusChange",
                "[FromStatus] IS NULL OR " +
                "[FromStatus] <> [ToStatus]");
        });

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Id)
            .ValueGeneratedNever();

        builder.Property(h => h.FromStatus)
            .HasConversion<byte?>();

        builder.Property(h => h.ToStatus)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(h => h.ChangedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.Property(h => h.Remarks)
            .HasMaxLength(1000);

        builder.HasOne<Complaint>()
            .WithMany()
            .HasForeignKey(h => h.ComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => new
        {
            h.ComplaintId,
            h.ChangedAtUtc
        });
    }
}
