
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class StaffProfile
{
    private StaffProfile() { }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string EmployeeNumber { get; private set; } = string.Empty;

    public Guid DepartmentId { get; private set; }

    public bool IsAvailable { get; private set; }

    public static StaffProfile Create(
        Guid userId,
        string employeeNumber,
        Guid departmentId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "Valid user ID is required.",
                nameof(userId));

        if (string.IsNullOrWhiteSpace(employeeNumber) ||
            employeeNumber.Trim().Length > 30)
            throw new ArgumentException(
                "Employee number must contain between 1 and 30 characters.",
                nameof(employeeNumber));

        if (departmentId == Guid.Empty)
            throw new ArgumentException(
                "Valid department ID is required.",
                nameof(departmentId));

        return new StaffProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            EmployeeNumber = employeeNumber.Trim(),
            DepartmentId = departmentId,
            IsAvailable = true
        };
    }

    public void ChangeDepartment(Guid departmentId)
    {
        if (departmentId == Guid.Empty)
            throw new ArgumentException(
                "Valid department ID is required.",
                nameof(departmentId));

        DepartmentId = departmentId;
    }

    public void SetAvailability(bool isAvailable)
    {
        IsAvailable = isAvailable;
    }
}
