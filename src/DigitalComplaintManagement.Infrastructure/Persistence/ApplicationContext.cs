
using DigitalComplaintManagement.Domain.Entities;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DigitalComplaintManagement.Infrastructure.Persistence;

public sealed class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Complaint> Complaints => Set<Complaint>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<ComplaintCategory> ComplaintCategories
        => Set<ComplaintCategory>();

    public DbSet<Location> Locations => Set<Location>();

    public DbSet<StudentProfile> StudentProfiles
        => Set<StudentProfile>();

    public DbSet<StaffProfile> StaffProfiles
        => Set<StaffProfile>();

    public DbSet<ComplaintAssignment> ComplaintAssignments
        => Set<ComplaintAssignment>();

    public DbSet<ComplaintStatusHistory> ComplaintStatusHistories
        => Set<ComplaintStatusHistory>();

    public DbSet<ComplaintAttachment> ComplaintAttachments
        => Set<ComplaintAttachment>();

    public DbSet<ComplaintComment> ComplaintComments
        => Set<ComplaintComment>();

    public DbSet<ComplaintFeedback> ComplaintFeedback
        => Set<ComplaintFeedback>();

    public DbSet<Notification> Notifications
        => Set<Notification>();

    public DbSet<RefreshToken> RefreshTokens
        => Set<RefreshToken>();

    public DbSet<AuditLog> AuditLogs
        => Set<AuditLog>();

    public DbSet<NotificationOutbox> NotificationOutbox
        => Set<NotificationOutbox>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
