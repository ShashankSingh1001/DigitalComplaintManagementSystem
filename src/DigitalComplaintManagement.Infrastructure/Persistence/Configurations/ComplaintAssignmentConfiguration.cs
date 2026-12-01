
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class ComplaintAssignmentConfiguration
    : IEntityTypeConfiguration<ComplaintAssignment>
{
    public void Configure(
        EntityTypeBuilder<ComplaintAssignment> builder)
    {
        builder.ToTable("ComplaintAssignments", table =>
        {
            table.HasCheckConstraint(
                "CK_ComplaintAssignments_Dates",
                "[UnassignedAtUtc] IS NULL OR " +
                "[UnassignedAtUtc] >= [AssignedAtUtc]");
        });

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedNever();

        builder.Property(a => a.AssignedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.Property(a => a.UnassignedAtUtc)
            .HasColumnType("datetime2(3)");

        builder.Property(a => a.Reason)
            .HasMaxLength(500);

        builder.HasOne<Complaint>()
            .WithMany()
            .HasForeignKey(a => a.ComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<StaffProfile>()
            .WithMany()
            .HasForeignKey(a => a.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(a => a.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new
        {
            a.ComplaintId,
            a.AssignedAtUtc
        });

        builder.HasIndex(a => a.ComplaintId)
            .IsUnique()
            .HasFilter("[UnassignedAtUtc] IS NULL");
    }
}
