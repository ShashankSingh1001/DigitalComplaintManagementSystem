
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class StaffProfileConfiguration
    : IEntityTypeConfiguration<StaffProfile>
{
    public void Configure(EntityTypeBuilder<StaffProfile> builder)
    {
        builder.ToTable("StaffProfiles");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedNever();

        builder.Property(s => s.EmployeeNumber)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(s => s.EmployeeNumber)
            .IsUnique();

        builder.HasIndex(s => s.UserId)
            .IsUnique();

        builder.Property(s => s.IsAvailable)
            .IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<StaffProfile>(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Department>()
            .WithMany()
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => s.DepartmentId);
    }
}
