
namespace DigitalComplaintManagement.Domain.Enums;

public enum NotificationType : byte
{
    ComplaintCreated = 1,
    ComplaintAssigned = 2,
    ComplaintInProgress = 3,
    ComplaintResolved = 4,
    ComplaintClosed = 5
}
