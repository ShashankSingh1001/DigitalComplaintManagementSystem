
using DigitalComplaintManagement.Domain.Enums;

namespace DigitalComplaintManagement.Domain.Entities;

public sealed class Location
{
    private Location() { }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public LocationType Type { get; private set; }

    public Guid? ParentLocationId { get; private set; }

    public bool IsActive { get; private set; }

    public static Location Create(
        string name,
        LocationType type,
        Guid? parentLocationId = null)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length > 150)
            throw new ArgumentException(
                "Location name must contain between 1 and 150 characters.",
                nameof(name));

        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));

        if (parentLocationId == Guid.Empty)
            throw new ArgumentException(
                "Invalid parent location ID.",
                nameof(parentLocationId));

        if (type == LocationType.Campus &&
            parentLocationId.HasValue)
            throw new ArgumentException(
                "A campus cannot have a parent location.");

        if (type != LocationType.Campus &&
            !parentLocationId.HasValue)
            throw new ArgumentException(
                "A non-campus location must have a parent location.");

        return new Location
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Type = type,
            ParentLocationId = parentLocationId,
            IsActive = true
        };
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length > 150)
            throw new ArgumentException(
                "Location name must contain between 1 and 150 characters.",
                nameof(name));

        Name = name.Trim();
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
