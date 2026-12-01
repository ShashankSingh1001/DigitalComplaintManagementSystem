
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class ComplaintAssignment
{
    private ComplaintAssignment() { }

    public Guid Id { get; private set; }

    public Guid ComplaintId { get; private set; }

    public Guid StaffId { get; private set; }

    public Guid AssignedByUserId { get; private set; }

    public DateTime AssignedAtUtc { get; private set; }

    public DateTime? UnassignedAtUtc { get; private set; }

    public string? Reason { get; private set; }

    public static ComplaintAssignment Create(
        Guid complaintId,
        Guid staffId,
        Guid assignedByUserId,
        string? reason = null)
    {
        if (complaintId == Guid.Empty)
            throw new ArgumentException(
                "Valid complaint ID is required.",
                nameof(complaintId));

        if (staffId == Guid.Empty)
            throw new ArgumentException(
                "Valid staff ID is required.",
                nameof(staffId));

        if (assignedByUserId == Guid.Empty)
            throw new ArgumentException(
                "Valid assigning user ID is required.",
                nameof(assignedByUserId));

        if (reason?.Trim().Length > 500)
            throw new ArgumentException(
                "Assignment reason cannot exceed 500 characters.",
                nameof(reason));

        return new ComplaintAssignment
        {
            Id = Guid.NewGuid(),
            ComplaintId = complaintId,
            StaffId = staffId,
            AssignedByUserId = assignedByUserId,
            AssignedAtUtc = DateTime.UtcNow,
            Reason = reason?.Trim()
        };
    }

    public void EndAssignment()
    {
        if (UnassignedAtUtc.HasValue)
            throw new InvalidOperationException(
                "This assignment has already ended.");

        UnassignedAtUtc = DateTime.UtcNow;
    }
}
