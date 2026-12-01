
using DigitalComplaintManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class ComplaintCategoryConfiguration
    : IEntityTypeConfiguration<ComplaintCategory>
{
    public void Configure(
        EntityTypeBuilder<ComplaintCategory> builder)
    {
        builder.ToTable("ComplaintCategories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.Property(c => c.Description)
            .HasMaxLength(500);

        builder.Property(c => c.DepartmentId)
            .IsRequired(false);

        builder.Property(c => c.IsActive)
            .IsRequired();

        builder.HasOne<Department>()
            .WithMany()
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
