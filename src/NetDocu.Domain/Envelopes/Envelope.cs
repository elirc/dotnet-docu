using NetDocu.Domain.Common;

namespace NetDocu.Domain.Envelopes;

public sealed class Envelope : AuditableEntity
{
    private readonly List<Recipient> _recipients = [];
    private readonly List<EnvelopeDocument> _documents = [];

    private Envelope() { }

    public Envelope(Guid ownerId, string subject, string? message)
    {
        OwnerId = ownerId;
        Subject = subject.Trim();
        Message = message?.Trim();
    }

    public Guid OwnerId { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public string? Message { get; private set; }
    public EnvelopeStatus Status { get; private set; } = EnvelopeStatus.Draft;
    public DateTimeOffset? SentAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public IReadOnlyCollection<Recipient> Recipients => _recipients.AsReadOnly();
    public IReadOnlyCollection<EnvelopeDocument> Documents => _documents.AsReadOnly();

    public void AttachDocument(Guid documentId)
    {
        if (Status != EnvelopeStatus.Draft)
        {
            throw new DomainException("Documents can only be attached to draft envelopes.");
        }

        if (_documents.Any(document => document.DocumentId == documentId))
        {
            return;
        }

        _documents.Add(new EnvelopeDocument(Id, documentId, _documents.Count + 1));
    }

    public Recipient AddRecipient(string name, string email, int routingOrder)
    {
        if (Status != EnvelopeStatus.Draft)
        {
            throw new DomainException("Recipients can only be changed on draft envelopes.");
        }

        var recipient = new Recipient(name, email, routingOrder);
        _recipients.Add(recipient);
        return recipient;
    }

    public void Send(DateTimeOffset now)
    {
        if (Status != EnvelopeStatus.Draft)
        {
            throw new DomainException("Only draft envelopes can be sent.");
        }

        if (_documents.Count == 0)
        {
            throw new DomainException("At least one document is required.");
        }

        if (_recipients.Count == 0)
        {
            throw new DomainException("At least one recipient is required.");
        }

        if (_recipients.Any(recipient => recipient.Fields.Count == 0))
        {
            throw new DomainException("Every recipient needs at least one signing field.");
        }

        Status = EnvelopeStatus.Sent;
        SentAt = now;
        MarkUpdated(now);
    }

    public void CompleteRecipient(Guid recipientId, IReadOnlyDictionary<Guid, string> fieldValues, DateTimeOffset now)
    {
        if (Status != EnvelopeStatus.Sent)
        {
            throw new DomainException("Envelope is not available for signing.");
        }

        var recipient = _recipients.SingleOrDefault(item => item.Id == recipientId)
            ?? throw new DomainException("Recipient was not found.");

        recipient.Sign(fieldValues, now);

        if (_recipients.All(item => item.Status == RecipientStatus.Signed))
        {
            Status = EnvelopeStatus.Completed;
            CompletedAt = now;
        }

        MarkUpdated(now);
    }

    public void Void(DateTimeOffset now)
    {
        if (Status == EnvelopeStatus.Completed)
        {
            throw new DomainException("Completed envelopes cannot be voided.");
        }

        Status = EnvelopeStatus.Voided;
        MarkUpdated(now);
    }
}
