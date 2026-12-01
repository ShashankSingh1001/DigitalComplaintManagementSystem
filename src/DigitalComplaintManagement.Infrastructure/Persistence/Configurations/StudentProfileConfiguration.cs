
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class StudentProfileConfiguration
    : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.ToTable("StudentProfiles");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedNever();

        builder.Property(s => s.StudentNumber)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(s => s.StudentNumber)
            .IsUnique();

        builder.Property(s => s.AcademicDepartment)
            .HasMaxLength(100);

        builder.HasIndex(s => s.UserId)
            .IsUnique();

        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<StudentProfile>(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(s => s.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
