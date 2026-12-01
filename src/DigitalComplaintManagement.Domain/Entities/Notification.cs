
using DigitalComplaintManagement.Domain.Enums;

namespace DigitalComplaintManagement.Domain.Entities;

public sealed class Notification
{
    private Notification() { }

    public Guid Id { get; private set; }

    public Guid RecipientUserId { get; private set; }

    public NotificationType Type { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public Guid? RelatedComplaintId { get; private set; }

    public bool IsRead { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? ReadAtUtc { get; private set; }

    public static Notification Create(
        Guid recipientUserId,
        NotificationType type,
        string title,
        string message,
        Guid? relatedComplaintId = null)
    {
        if (recipientUserId == Guid.Empty)
            throw new ArgumentException(
                "Valid recipient user ID is required.",
                nameof(recipientUserId));

        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));

        if (string.IsNullOrWhiteSpace(title) ||
            title.Trim().Length > 200)
            throw new ArgumentException(
                "Notification title must contain between 1 and 200 characters.",
                nameof(title));

        if (string.IsNullOrWhiteSpace(message) ||
            message.Trim().Length > 2000)
            throw new ArgumentException(
                "Notification message must contain between 1 and 2000 characters.",
                nameof(message));

        if (relatedComplaintId == Guid.Empty)
            throw new ArgumentException(
                "Invalid complaint ID.",
                nameof(relatedComplaintId));

        return new Notification
        {
            Id = Guid.NewGuid(),
            RecipientUserId = recipientUserId,
            Type = type,
            Title = title.Trim(),
            Message = message.Trim(),
            RelatedComplaintId = relatedComplaintId,
            IsRead = false,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void MarkAsRead()
    {
        if (IsRead)
            return;

        IsRead = true;
        ReadAtUtc = DateTime.UtcNow;
    }
}
