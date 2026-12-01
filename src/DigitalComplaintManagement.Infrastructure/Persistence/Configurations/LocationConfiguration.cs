
using DigitalComplaintManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Configurations;

public sealed class LocationConfiguration
    : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Locations", table =>
        {
            table.HasCheckConstraint(
                "CK_Locations_Type",
                "[Type] BETWEEN 1 AND 5");

            table.HasCheckConstraint(
                "CK_Locations_Parent",
                "([Type] = 1 AND [ParentLocationId] IS NULL) OR " +
                "([Type] <> 1 AND [ParentLocationId] IS NOT NULL)");

            table.HasCheckConstraint(
                "CK_Locations_SelfReference",
                "[ParentLocationId] IS NULL OR " +
                "[ParentLocationId] <> [Id]");
        });

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id)
            .ValueGeneratedNever();

        builder.Property(l => l.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(l => l.Type)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(l => l.IsActive)
            .IsRequired();

        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(l => l.ParentLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => new
        {
            l.ParentLocationId,
            l.Name
        })
        .IsUnique()
        .HasFilter(null);
    }
}
