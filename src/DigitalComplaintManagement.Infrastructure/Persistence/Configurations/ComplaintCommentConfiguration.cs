
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class ComplaintCommentConfiguration
    : IEntityTypeConfiguration<ComplaintComment>
{
    public void Configure(
        EntityTypeBuilder<ComplaintComment> builder)
    {
        builder.ToTable("ComplaintComments");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.CommentText)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(c => c.IsInternal)
            .IsRequired();

        builder.Property(c => c.CreatedAtUtc)
            .HasColumnType("datetime2(3)")
            .IsRequired();

        builder.HasOne<Complaint>()
            .WithMany()
            .HasForeignKey(c => c.ComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(c => c.AuthorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => new
        {
            c.ComplaintId,
            c.CreatedAtUtc
        });
    }
}
