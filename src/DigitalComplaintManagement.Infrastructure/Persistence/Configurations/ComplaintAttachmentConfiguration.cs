
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class ComplaintAttachmentConfiguration
    : IEntityTypeConfiguration<ComplaintAttachment>
{
    public void Configure(
        EntityTypeBuilder<ComplaintAttachment> builder)
    {
        builder.ToTable("ComplaintAttachments", table =>
        {
            table.HasCheckConstraint(
                "CK_ComplaintAttachments_FileSize",
                "[FileSizeBytes] > 0");
        });

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedNever();

        builder.Property(a => a.StorageKey)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(a => a.OriginalFileName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(a => a.ContentType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.FileSizeBytes)
            .IsRequired();

        builder.Property(a => a.UploadedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.HasOne<Complaint>()
            .WithMany()
            .HasForeignKey(a => a.ComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(a => a.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.ComplaintId);

        builder.HasIndex(a => a.StorageKey)
            .IsUnique();
    }
}
