
using DigitalComplaintManagement.Domain.Enums;

namespace DigitalComplaintManagement.Domain.Entities;

public sealed class Complaint
{
    private Complaint() { }

    public Guid Id { get; private set; }

    public string ComplaintNumber { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public Guid StudentId { get; private set; }

    public Guid CategoryId { get; private set; }

    public Guid LocationId { get; private set; }

    public ComplaintPriority Priority { get; private set; }

    public ComplaintStatus Status { get; private set; }

    public Guid? AssignedStaffId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public DateTime? ResolvedAtUtc { get; private set; }

    public DateTime? ClosedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public static Complaint Create(
        string complaintNumber,
        string title,
        string description,
        Guid studentId,
        Guid categoryId,
        Guid locationId,
        ComplaintPriority priority)
    {
        if (string.IsNullOrWhiteSpace(complaintNumber) ||
            complaintNumber.Trim().Length > 30)
            throw new ArgumentException("Invalid complaint number.");

        if (string.IsNullOrWhiteSpace(title) ||
            title.Trim().Length > 200)
            throw new ArgumentException("Title must be between 1 and 200 characters.");

        if (string.IsNullOrWhiteSpace(description) ||
            description.Trim().Length > 4000)
            throw new ArgumentException("Description must be between 1 and 4000 characters.");

        if (studentId == Guid.Empty ||
            categoryId == Guid.Empty ||
            locationId == Guid.Empty)
            throw new ArgumentException("Valid student, category and location IDs are required.");

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        var now = DateTime.UtcNow;

        return new Complaint
        {
            Id = Guid.NewGuid(),
            ComplaintNumber = complaintNumber.Trim(),
            Title = title.Trim(),
            Description = description.Trim(),
            StudentId = studentId,
            CategoryId = categoryId,
            LocationId = locationId,
            Priority = priority,
            Status = ComplaintStatus.Raised,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void Assign(Guid staffId)
    {
        if (Status != ComplaintStatus.Raised)
            throw new InvalidOperationException(
                "Only raised complaints can be assigned.");

        if (staffId == Guid.Empty)
            throw new ArgumentException("Invalid staff ID.");

        AssignedStaffId = staffId;
        Status = ComplaintStatus.Assigned;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void StartWork(Guid staffId)
    {
        if (Status != ComplaintStatus.Assigned)
            throw new InvalidOperationException(
                "Complaint must be assigned before work can start.");

        if (AssignedStaffId != staffId || staffId == Guid.Empty)
            throw new InvalidOperationException(
                "Only assigned staff can start work.");

        Status = ComplaintStatus.InProgress;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Resolve(Guid staffId, string resolutionRemarks)
    {
        if (Status != ComplaintStatus.InProgress)
            throw new InvalidOperationException(
                "Only in-progress complaints can be resolved.");

        if (AssignedStaffId != staffId || staffId == Guid.Empty)
            throw new InvalidOperationException(
                "Only assigned staff can resolve this complaint.");

        if (string.IsNullOrWhiteSpace(resolutionRemarks))
            throw new ArgumentException(
                "Resolution remarks are required.",
                nameof(resolutionRemarks));

        if (resolutionRemarks.Trim().Length > 1000)
            throw new ArgumentException(
                "Resolution remarks cannot exceed 1000 characters.",
                nameof(resolutionRemarks));

        var now = DateTime.UtcNow;

        Status = ComplaintStatus.Resolved;
        ResolvedAtUtc = now;
        UpdatedAtUtc = now;
    }

    public void Close()
    {
        if (Status != ComplaintStatus.Resolved)
            throw new InvalidOperationException(
                "Only resolved complaints can be closed.");

        var now = DateTime.UtcNow;

        Status = ComplaintStatus.Closed;
        ClosedAtUtc = now;
        UpdatedAtUtc = now;
    }
}
