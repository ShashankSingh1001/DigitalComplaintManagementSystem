
using DigitalComplaintManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class ComplaintConfiguration
    : IEntityTypeConfiguration<Complaint>
{
    public void Configure(EntityTypeBuilder<Complaint> builder)
    {
        builder.ToTable("Complaints", table =>
        {
            table.HasCheckConstraint(
                "CK_Complaints_Priority",
                "[Priority] BETWEEN 1 AND 4");

            table.HasCheckConstraint(
                "CK_Complaints_Status",
                "[Status] BETWEEN 1 AND 5");

            table.HasCheckConstraint(
                "CK_Complaints_ResolvedAtUtc",
                "[ResolvedAtUtc] IS NULL OR " +
                "[ResolvedAtUtc] >= [CreatedAtUtc]");

            table.HasCheckConstraint(
                "CK_Complaints_ClosedAtUtc",
                "[ClosedAtUtc] IS NULL OR " +
                "([ResolvedAtUtc] IS NOT NULL AND " +
                "[ClosedAtUtc] >= [ResolvedAtUtc])");

            table.HasCheckConstraint(
                "CK_Complaints_AssignedStaff",
                "([Status] = 1 AND [AssignedStaffId] IS NULL) OR " +
                "([Status] BETWEEN 2 AND 5 AND [AssignedStaffId] IS NOT NULL)");

            table.HasCheckConstraint(
                "CK_Complaints_ResolutionStatus",
                "([Status] BETWEEN 1 AND 3 AND [ResolvedAtUtc] IS NULL) OR " +
                "([Status] IN (4, 5) AND [ResolvedAtUtc] IS NOT NULL)");

            table.HasCheckConstraint(
                "CK_Complaints_ClosureStatus",
                "([Status] BETWEEN 1 AND 4 AND [ClosedAtUtc] IS NULL) OR " +
                "([Status] = 5 AND [ClosedAtUtc] IS NOT NULL)");

            table.HasCheckConstraint(
                "CK_Complaints_UpdatedAtUtc",
                "[UpdatedAtUtc] >= [CreatedAtUtc]");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.ComplaintNumber)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(c => c.ComplaintNumber)
            .IsUnique();

        builder.Property(c => c.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(c => c.Priority)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(c => c.Status)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(c => c.CreatedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.Property(c => c.UpdatedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.Property(c => c.ResolvedAtUtc)
            .HasColumnType("datetime2(3)");

        builder.Property(c => c.ClosedAtUtc)
            .HasColumnType("datetime2(3)");

        builder.Property(c => c.RowVersion)
            .IsRowVersion();

        // Relationships

        builder.HasOne<StudentProfile>()
            .WithMany()
            .HasForeignKey(c => c.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ComplaintCategory>()
            .WithMany()
            .HasForeignKey(c => c.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(c => c.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<StaffProfile>()
            .WithMany()
            .HasForeignKey(c => c.AssignedStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        // Query indexes

        builder.HasIndex(c => new
        {
            c.StudentId,
            c.CreatedAtUtc
        });

        builder.HasIndex(c => new
        {
            c.AssignedStaffId,
            c.Status
        });

        builder.HasIndex(c => new
        {
            c.Status,
            c.Priority,
            c.CreatedAtUtc
        });

        builder.HasIndex(c => new
        {
            c.CategoryId,
            c.CreatedAtUtc
        });
    }
}
