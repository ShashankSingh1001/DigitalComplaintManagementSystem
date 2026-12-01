
namespace DigitalComplaintManagement.Domain.Entities;

public sealed class ComplaintAttachment
{
    private ComplaintAttachment() { }

    public Guid Id { get; private set; }

    public Guid ComplaintId { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public string OriginalFileName { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long FileSizeBytes { get; private set; }

    public Guid UploadedByUserId { get; private set; }

    public DateTime UploadedAtUtc { get; private set; }

    public static ComplaintAttachment Create(
        Guid complaintId,
        string storageKey,
        string originalFileName,
        string contentType,
        long fileSizeBytes,
        Guid uploadedByUserId)
    {
        if (complaintId == Guid.Empty)
            throw new ArgumentException(
                "Valid complaint ID is required.",
                nameof(complaintId));

        if (uploadedByUserId == Guid.Empty)
            throw new ArgumentException(
                "Valid uploader ID is required.",
                nameof(uploadedByUserId));

        if (string.IsNullOrWhiteSpace(storageKey) ||
            storageKey.Trim().Length > 500)
            throw new ArgumentException(
                "Invalid storage key.",
                nameof(storageKey));

        if (string.IsNullOrWhiteSpace(originalFileName) ||
            originalFileName.Trim().Length > 255)
            throw new ArgumentException(
                "Invalid file name.",
                nameof(originalFileName));

        if (string.IsNullOrWhiteSpace(contentType) ||
            contentType.Trim().Length > 100)
            throw new ArgumentException(
                "Invalid content type.",
                nameof(contentType));

        if (fileSizeBytes <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(fileSizeBytes),
                "File size must be greater than zero.");

        return new ComplaintAttachment
        {
            Id = Guid.NewGuid(),
            ComplaintId = complaintId,
            StorageKey = storageKey.Trim(),
            OriginalFileName = originalFileName.Trim(),
            ContentType = contentType.Trim(),
            FileSizeBytes = fileSizeBytes,
            UploadedByUserId = uploadedByUserId,
            UploadedAtUtc = DateTime.UtcNow
        };
    }
}
