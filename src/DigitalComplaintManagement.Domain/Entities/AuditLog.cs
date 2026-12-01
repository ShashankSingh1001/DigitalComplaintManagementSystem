
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class AuditLog
{
    private AuditLog() { }

    public Guid Id { get; private set; }

    public Guid? ActorUserId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string EntityType { get; private set; } = string.Empty;

    public Guid? EntityId { get; private set; }

    public DateTime OccurredAtUtc { get; private set; }

    public string? CorrelationId { get; private set; }

    public string? ChangesJson { get; private set; }

    public static AuditLog Create(
        string action,
        string entityType,
        Guid? actorUserId = null,
        Guid? entityId = null,
        string? correlationId = null,
        string? changesJson = null)
    {
        if (string.IsNullOrWhiteSpace(action) ||
            action.Trim().Length > 100)
            throw new ArgumentException(
                "Action must contain between 1 and 100 characters.",
                nameof(action));

        if (string.IsNullOrWhiteSpace(entityType) ||
            entityType.Trim().Length > 100)
            throw new ArgumentException(
                "Entity type must contain between 1 and 100 characters.",
                nameof(entityType));

        if (actorUserId == Guid.Empty)
            throw new ArgumentException(
                "Invalid actor user ID.",
                nameof(actorUserId));

        if (entityId == Guid.Empty)
            throw new ArgumentException(
                "Invalid entity ID.",
                nameof(entityId));

        if (correlationId?.Trim().Length > 100)
            throw new ArgumentException(
                "Correlation ID cannot exceed 100 characters.",
                nameof(correlationId));

        return new AuditLog
        {
            Id = Guid.NewGuid(),
            ActorUserId = actorUserId,
            Action = action.Trim(),
            EntityType = entityType.Trim(),
            EntityId = entityId,
            OccurredAtUtc = DateTime.UtcNow,
            CorrelationId = correlationId?.Trim(),
            ChangesJson = changesJson
        };
    }
}
