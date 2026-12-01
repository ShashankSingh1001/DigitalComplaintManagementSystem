
using DigitalComplaintManagement.Domain.Enums;

namespace DigitalComplaintManagement.Domain.Entities;

public sealed class ComplaintStatusHistory
{
    private ComplaintStatusHistory() { }

    public Guid Id { get; private set; }

    public Guid ComplaintId { get; private set; }

    public ComplaintStatus? FromStatus { get; private set; }

    public ComplaintStatus ToStatus { get; private set; }

    public Guid ChangedByUserId { get; private set; }

    public DateTime ChangedAtUtc { get; private set; }

    public string? Remarks { get; private set; }

    public static ComplaintStatusHistory Create(
        Guid complaintId,
        ComplaintStatus? fromStatus,
        ComplaintStatus toStatus,
        Guid changedByUserId,
        string? remarks = null)
    {
        if (complaintId == Guid.Empty)
            throw new ArgumentException(
                "Valid complaint ID is required.",
                nameof(complaintId));

        if (changedByUserId == Guid.Empty)
            throw new ArgumentException(
                "Valid user ID is required.",
                nameof(changedByUserId));

        if (!Enum.IsDefined(toStatus))
            throw new ArgumentOutOfRangeException(
                nameof(toStatus));

        if (fromStatus.HasValue &&
            !Enum.IsDefined(fromStatus.Value))
            throw new ArgumentOutOfRangeException(
                nameof(fromStatus));

        if (fromStatus == toStatus)
            throw new ArgumentException(
                "Previous and new statuses cannot be the same.");

        if (remarks?.Trim().Length > 1000)
            throw new ArgumentException(
                "Remarks cannot exceed 1000 characters.",
                nameof(remarks));

        if (toStatus == ComplaintStatus.Resolved &&
            string.IsNullOrWhiteSpace(remarks))
            throw new ArgumentException(
                "Resolution remarks are required.",
                nameof(remarks));

        return new ComplaintStatusHistory
        {
            Id = Guid.NewGuid(),
            ComplaintId = complaintId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            ChangedByUserId = changedByUserId,
            ChangedAtUtc = DateTime.UtcNow,
            Remarks = remarks?.Trim()
        };
    }
}
