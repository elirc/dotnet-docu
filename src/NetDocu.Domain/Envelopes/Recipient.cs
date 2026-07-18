using NetDocu.Domain.Common;

namespace NetDocu.Domain.Envelopes;

public sealed class Recipient : AuditableEntity
{
    private readonly List<SignatureField> _fields = [];

    private Recipient() { }

    public Recipient(string name, string email, int routingOrder)
    {
        Name = name;
        Email = email.ToLowerInvariant();
        RoutingOrder = routingOrder;
    }

    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public int RoutingOrder { get; private set; }
    public RecipientStatus Status { get; private set; } = RecipientStatus.Pending;
    public DateTimeOffset? ViewedAt { get; private set; }
    public DateTimeOffset? SignedAt { get; private set; }
    public IReadOnlyCollection<SignatureField> Fields => _fields.AsReadOnly();

    public SignatureField AddField(Guid documentId, SignatureFieldType type, int pageNumber, decimal x, decimal y, decimal width, decimal height, bool required)
    {
        var field = new SignatureField(Id, documentId, type, pageNumber, x, y, width, height, required);
        _fields.Add(field);
        return field;
    }

    public void MarkViewed(DateTimeOffset now)
    {
        if (Status == RecipientStatus.Pending)
        {
            Status = RecipientStatus.Viewed;
            ViewedAt = now;
            MarkUpdated(now);
        }
    }

    public void Sign(IReadOnlyDictionary<Guid, string> fieldValues, DateTimeOffset now)
    {
        if (Status is RecipientStatus.Signed or RecipientStatus.Declined)
        {
            throw new DomainException("Recipient cannot sign in the current state.");
        }

        foreach (var field in _fields)
        {
            if (fieldValues.TryGetValue(field.Id, out var value))
            {
                field.Complete(value, now);
            }
        }

        if (_fields.Any(field => field.Required && !field.IsComplete))
        {
            throw new DomainException("All required fields must be completed.");
        }

        Status = RecipientStatus.Signed;
        SignedAt = now;
        MarkUpdated(now);
    }
}
