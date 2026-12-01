
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class StudentProfile
{
    private StudentProfile() { }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string StudentNumber { get; private set; } = string.Empty;

    public string? AcademicDepartment { get; private set; }

    public Guid? LocationId { get; private set; }

    public static StudentProfile Create(
        Guid userId,
        string studentNumber,
        string? academicDepartment = null,
        Guid? locationId = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "Valid user ID is required.",
                nameof(userId));

        if (string.IsNullOrWhiteSpace(studentNumber) ||
            studentNumber.Trim().Length > 30)
            throw new ArgumentException(
                "Student number must contain between 1 and 30 characters.",
                nameof(studentNumber));

        if (academicDepartment?.Trim().Length > 100)
            throw new ArgumentException(
                "Academic department cannot exceed 100 characters.",
                nameof(academicDepartment));

        if (locationId == Guid.Empty)
            throw new ArgumentException(
                "Invalid location ID.",
                nameof(locationId));

        return new StudentProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            StudentNumber = studentNumber.Trim(),
            AcademicDepartment = academicDepartment?.Trim(),
            LocationId = locationId
        };
    }

    public void UpdateAcademicDetails(
        string? academicDepartment,
        Guid? locationId)
    {
        if (academicDepartment?.Trim().Length > 100)
            throw new ArgumentException(
                "Academic department cannot exceed 100 characters.",
                nameof(academicDepartment));

        if (locationId == Guid.Empty)
            throw new ArgumentException(
                "Invalid location ID.",
                nameof(locationId));

        AcademicDepartment = academicDepartment?.Trim();
        LocationId = locationId;
    }
}
