
using DigitalComplaintManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class ComplaintFeedbackConfiguration
    : IEntityTypeConfiguration<ComplaintFeedback>
{
    public void Configure(
        EntityTypeBuilder<ComplaintFeedback> builder)
    {
        builder.ToTable("ComplaintFeedback", table =>
        {
            table.HasCheckConstraint(
                "CK_ComplaintFeedback_Rating",
                "[Rating] BETWEEN 1 AND 5");
        });

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id)
            .ValueGeneratedNever();

        builder.Property(f => f.Rating)
            .IsRequired();

        builder.Property(f => f.Comments)
            .HasMaxLength(1000);

        builder.Property(f => f.SubmittedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.HasOne<Complaint>()
            .WithOne()
            .HasForeignKey<ComplaintFeedback>(f => f.ComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<StudentProfile>()
            .WithMany()
            .HasForeignKey(f => f.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(f => f.ComplaintId)
            .IsUnique();
    }
}
