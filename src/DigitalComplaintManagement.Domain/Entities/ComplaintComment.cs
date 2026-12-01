
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class ComplaintComment
{
    private ComplaintComment() { }

    public Guid Id { get; private set; }

    public Guid ComplaintId { get; private set; }

    public Guid AuthorUserId { get; private set; }

    public string CommentText { get; private set; } = string.Empty;

    public bool IsInternal { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static ComplaintComment Create(
        Guid complaintId,
        Guid authorUserId,
        string commentText,
        bool isInternal = false)
    {
        if (complaintId == Guid.Empty)
            throw new ArgumentException(
                "Valid complaint ID is required.",
                nameof(complaintId));

        if (authorUserId == Guid.Empty)
            throw new ArgumentException(
                "Valid author ID is required.",
                nameof(authorUserId));

        if (string.IsNullOrWhiteSpace(commentText) ||
            commentText.Trim().Length > 2000)
            throw new ArgumentException(
                "Comment must contain between 1 and 2000 characters.",
                nameof(commentText));

        return new ComplaintComment
        {
            Id = Guid.NewGuid(),
            ComplaintId = complaintId,
            AuthorUserId = authorUserId,
            CommentText = commentText.Trim(),
            IsInternal = isInternal,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
