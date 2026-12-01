
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class NotificationOutbox
{
    private NotificationOutbox() { }

    public Guid Id { get; private set; }

    public string EventType { get; private set; } = string.Empty;

    public string PayloadJson { get; private set; } = string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public DateTime? ProcessedAtUtc { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static NotificationOutbox Create(
        string eventType,
        string payloadJson)
    {
        if (string.IsNullOrWhiteSpace(eventType) ||
            eventType.Trim().Length > 150)
            throw new ArgumentException(
                "Event type must contain between 1 and 150 characters.",
                nameof(eventType));

        if (string.IsNullOrWhiteSpace(payloadJson))
            throw new ArgumentException(
                "Event payload is required.",
                nameof(payloadJson));

        return new NotificationOutbox
        {
            Id = Guid.NewGuid(),
            EventType = eventType.Trim(),
            PayloadJson = payloadJson,
            OccurredAtUtc = DateTime.UtcNow,
            AttemptCount = 0
        };
    }

    public void MarkAsProcessed()
    {
        if (ProcessedAtUtc.HasValue)
            return;

        ProcessedAtUtc = DateTime.UtcNow;
        LastError = null;
    }

    public void RecordFailure(string error)
    {
        if (ProcessedAtUtc.HasValue)
            throw new InvalidOperationException(
                "Cannot record failure for a processed event.");

        if (string.IsNullOrWhiteSpace(error))
            throw new ArgumentException(
                "Error description is required.",
                nameof(error));

        AttemptCount++;
        LastError = error.Trim()[..Math.Min(error.Trim().Length, 2000)];
    }
}
