
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class RefreshToken
{
    private RefreshToken() { }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? RevokedAtUtc { get; private set; }

    public Guid? ReplacedByTokenId { get; private set; }

    public bool IsActive =>
        RevokedAtUtc is null &&
        DateTime.UtcNow < ExpiresAtUtc;

    public static RefreshToken Create(
        Guid userId,
        string tokenHash,
        DateTime expiresAtUtc)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "Valid user ID is required.",
                nameof(userId));

        if (string.IsNullOrWhiteSpace(tokenHash) ||
            tokenHash.Length > 256)
            throw new ArgumentException(
                "Invalid token hash.",
                nameof(tokenHash));

        if (expiresAtUtc.Kind != DateTimeKind.Utc ||
            expiresAtUtc <= DateTime.UtcNow)
            throw new ArgumentException(
                "Expiration must be a future UTC timestamp.",
                nameof(expiresAtUtc));

        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAtUtc = expiresAtUtc,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Revoke(Guid? replacedByTokenId = null)
    {
        if (RevokedAtUtc.HasValue)
            throw new InvalidOperationException(
                "Token has already been revoked.");

        if (replacedByTokenId == Guid.Empty ||
            replacedByTokenId == Id)
            throw new ArgumentException(
                "Invalid replacement token ID.",
                nameof(replacedByTokenId));

        RevokedAtUtc = DateTime.UtcNow;
        ReplacedByTokenId = replacedByTokenId;
    }
}
