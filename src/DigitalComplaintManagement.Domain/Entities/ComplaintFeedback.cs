
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class ComplaintFeedback
{
    private ComplaintFeedback() { }

    public Guid Id { get; private set; }

    public Guid ComplaintId { get; private set; }

    public Guid StudentId { get; private set; }

    public byte Rating { get; private set; }

    public string? Comments { get; private set; }

    public DateTime SubmittedAtUtc { get; private set; }

    public static ComplaintFeedback Create(
        Guid complaintId,
        Guid studentId,
        byte rating,
        string? comments = null)
    {
        if (complaintId == Guid.Empty)
            throw new ArgumentException(
                "Valid complaint ID is required.",
                nameof(complaintId));

        if (studentId == Guid.Empty)
            throw new ArgumentException(
                "Valid student ID is required.",
                nameof(studentId));

        if (rating < 1 || rating > 5)
            throw new ArgumentOutOfRangeException(
                nameof(rating),
                "Rating must be between 1 and 5.");

        if (comments?.Trim().Length > 1000)
            throw new ArgumentException(
                "Feedback comments cannot exceed 1000 characters.",
                nameof(comments));

        return new ComplaintFeedback
        {
            Id = Guid.NewGuid(),
            ComplaintId = complaintId,
            StudentId = studentId,
            Rating = rating,
            Comments = comments?.Trim(),
            SubmittedAtUtc = DateTime.UtcNow
        };
    }
}
