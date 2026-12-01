
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class ComplaintCategory
{
    private ComplaintCategory() { }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid? DepartmentId { get; private set; }

    public bool IsActive { get; private set; }

    public static ComplaintCategory Create(
        string name,
        string? description = null,
        Guid? departmentId = null)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length > 100)
            throw new ArgumentException(
                "Category name must contain between 1 and 100 characters.",
                nameof(name));

        if (description?.Trim().Length > 500)
            throw new ArgumentException(
                "Description cannot exceed 500 characters.",
                nameof(description));

        if (departmentId == Guid.Empty)
            throw new ArgumentException(
                "Invalid department ID.",
                nameof(departmentId));

        return new ComplaintCategory
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            DepartmentId = departmentId,
            IsActive = true
        };
    }

    public void Update(
        string name,
        string? description,
        Guid? departmentId)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length > 100)
            throw new ArgumentException(
                "Category name must contain between 1 and 100 characters.",
                nameof(name));

        if (description?.Trim().Length > 500)
            throw new ArgumentException(
                "Description cannot exceed 500 characters.",
                nameof(description));

        if (departmentId == Guid.Empty)
            throw new ArgumentException(
                "Invalid department ID.",
                nameof(departmentId));

        Name = name.Trim();
        Description = description?.Trim();
        DepartmentId = departmentId;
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
