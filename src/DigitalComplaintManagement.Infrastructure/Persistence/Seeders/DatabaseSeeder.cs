
using DigitalComplaintManagement.Application.Constants;
using DigitalComplaintManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DigitalComplaintManagement.Domain.Enums;
using DigitalComplaintManagement.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;

namespace DigitalComplaintManagement.Infrastructure.Persistence.Seeders;

public sealed class DatabaseSeeder
{

    private readonly ApplicationDbContext _dbContext;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public DatabaseSeeder(
        ApplicationDbContext dbContext,
        RoleManager<IdentityRole<Guid>> roleManager,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        _dbContext = dbContext;
        _roleManager = roleManager;
        _userManager = userManager;
        _configuration = configuration;
    }


    private async Task SeedAdministratorAsync(
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var email = _configuration["SeedAdmin:Email"];
        var password = _configuration["SeedAdmin:Password"];
        var fullName = _configuration["SeedAdmin:FullName"];

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException(
                "Seed administrator email is not configured.");
        }

        email = email.Trim();

        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            if (!await _userManager.IsInRoleAsync(
                    existingUser,
                    RoleNames.Administrator))
            {
                throw new InvalidOperationException(
                    "The configured administrator email belongs " +
                    "to an existing non-administrator account.");
            }

            return;
        }

        if (string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fullName) ||
            fullName.Trim().Length > 150)
        {
            throw new InvalidOperationException(
                "Seed administrator configuration is invalid.");
        }

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                cancellationToken);

        var administrator = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(
            administrator,
            password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                createResult.Errors.Select(e => e.Description));

            throw new InvalidOperationException(
                $"Administrator creation failed: {errors}");
        }

        var roleResult = await _userManager.AddToRoleAsync(
            administrator,
            RoleNames.Administrator);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                roleResult.Errors.Select(e => e.Description));

            throw new InvalidOperationException(
                $"Administrator role assignment failed: {errors}");
        }

        await transaction.CommitAsync(cancellationToken);
    }


    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);

        await SeedDepartmentsAndCategoriesAsync(
            cancellationToken);

        await SeedLocationsAsync(cancellationToken);

        await SeedAdministratorAsync(cancellationToken);
    }


    private async Task SeedRolesAsync(
        CancellationToken cancellationToken)
    {
        string[] roles =
        [
            RoleNames.Student,
            RoleNames.MaintenanceStaff,
            RoleNames.Administrator
        ];

        foreach (var roleName in roles)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await _roleManager.RoleExistsAsync(roleName))
                continue;

            var role = new IdentityRole<Guid>(roleName)
            {
                Id = Guid.NewGuid()
            };

            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Failed to create role '{roleName}': {errors}");
            }
        }
    }


    private async Task SeedLocationsAsync(
        CancellationToken cancellationToken)
    {
        var campus = await GetOrCreateLocationAsync(
            "Main Campus",
            LocationType.Campus,
            null,
            cancellationToken);

        var hostel = await GetOrCreateLocationAsync(
            "Hostel A",
            LocationType.Building,
            campus.Id,
            cancellationToken);

        var hostelGroundFloor = await GetOrCreateLocationAsync(
            "Ground Floor",
            LocationType.Floor,
            hostel.Id,
            cancellationToken);

        var hostelFirstFloor = await GetOrCreateLocationAsync(
            "First Floor",
            LocationType.Floor,
            hostel.Id,
            cancellationToken);

        await GetOrCreateLocationAsync(
            "Room 101",
            LocationType.Room,
            hostelGroundFloor.Id,
            cancellationToken);

        await GetOrCreateLocationAsync(
            "Room 102",
            LocationType.Room,
            hostelGroundFloor.Id,
            cancellationToken);

        await GetOrCreateLocationAsync(
            "Room 201",
            LocationType.Room,
            hostelFirstFloor.Id,
            cancellationToken);

        await GetOrCreateLocationAsync(
            "Room 202",
            LocationType.Room,
            hostelFirstFloor.Id,
            cancellationToken);

        var academicBlock = await GetOrCreateLocationAsync(
            "Academic Block",
            LocationType.Building,
            campus.Id,
            cancellationToken);

        var academicGroundFloor = await GetOrCreateLocationAsync(
            "Ground Floor",
            LocationType.Floor,
            academicBlock.Id,
            cancellationToken);

        await GetOrCreateLocationAsync(
            "Computer Laboratory",
            LocationType.Room,
            academicGroundFloor.Id,
            cancellationToken);

        await GetOrCreateLocationAsync(
            "Electronics Laboratory",
            LocationType.Room,
            academicGroundFloor.Id,
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Location> GetOrCreateLocationAsync(
        string name,
        LocationType type,
        Guid? parentLocationId,
        CancellationToken cancellationToken)
    {
        var location = await _dbContext.Locations
            .SingleOrDefaultAsync(
                l => l.Name == name &&
                     l.ParentLocationId == parentLocationId,
                cancellationToken);

        if (location is not null)
        {
            if (location.Type != type)
            {
                throw new InvalidOperationException(
                    $"Location '{name}' has an unexpected location type.");
            }

            return location;
        }

        location = Location.Create(
            name,
            type,
            parentLocationId);

        _dbContext.Locations.Add(location);

        return location;
    }


    private async Task SeedDepartmentsAndCategoriesAsync(
        CancellationToken cancellationToken)
    {
        (string Department, string Category, string Description)[] seedData =
        [
            (
                "Electrical Maintenance",
                "Electricity",
                "Electrical faults, lighting, fans and power supply issues."
            ),
            (
                "IT Support",
                "Wi-Fi",
                "Internet connectivity and campus network issues."
            ),
            (
                "Plumbing Maintenance",
                "Plumbing",
                "Water supply, leakage and drainage issues."
            ),
            (
                "Housekeeping",
                "Cleanliness",
                "Cleaning, sanitation and waste management issues."
            ),
            (
                "Laboratory Maintenance",
                "Laboratories",
                "Laboratory equipment and facility maintenance issues."
            )
        ];

        foreach (var item in seedData)
        {
            var department = await _dbContext.Departments
                .SingleOrDefaultAsync(
                    d => d.Name == item.Department,
                    cancellationToken);

            if (department is null)
            {
                department = Department.Create(item.Department);

                _dbContext.Departments.Add(department);
            }

            var categoryExists = await _dbContext.ComplaintCategories
                .AnyAsync(
                    c => c.Name == item.Category,
                    cancellationToken);

            if (!categoryExists)
            {
                var category = ComplaintCategory.Create(
                    item.Category,
                    item.Description,
                    department.Id);

                _dbContext.ComplaintCategories.Add(category);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
