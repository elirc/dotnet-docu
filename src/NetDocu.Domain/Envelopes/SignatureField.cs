using NetDocu.Domain.Common;

namespace NetDocu.Domain.Envelopes;

public sealed class SignatureField : AuditableEntity
{
    private SignatureField() { }

    public SignatureField(
        Guid recipientId,
        Guid documentId,
        SignatureFieldType type,
        int pageNumber,
        decimal x,
        decimal y,
        decimal width,
        decimal height,
        bool required)
    {
        RecipientId = recipientId;
        DocumentId = documentId;
        Type = type;
        PageNumber = pageNumber;
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Required = required;
    }

    public Guid RecipientId { get; private set; }
    public Guid DocumentId { get; private set; }
    public SignatureFieldType Type { get; private set; }
    public int PageNumber { get; private set; }
    public decimal X { get; private set; }
    public decimal Y { get; private set; }
    public decimal Width { get; private set; }
    public decimal Height { get; private set; }
    public bool Required { get; private set; }
    public string? Value { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public bool IsComplete => !Required || !string.IsNullOrWhiteSpace(Value);

    public void Complete(string value, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Signature field value is required.");
        }

        Value = value.Trim();
        CompletedAt = now;
        MarkUpdated(now);
    }
}
