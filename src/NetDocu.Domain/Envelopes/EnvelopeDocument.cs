namespace NetDocu.Domain.Envelopes;

public sealed class EnvelopeDocument
{
    private EnvelopeDocument() { }

    public EnvelopeDocument(Guid envelopeId, Guid documentId, int order)
    {
        EnvelopeId = envelopeId;
        DocumentId = documentId;
        Order = order;
    }

    public Guid EnvelopeId { get; private set; }
    public Guid DocumentId { get; private set; }
    public int Order { get; private set; }
}
