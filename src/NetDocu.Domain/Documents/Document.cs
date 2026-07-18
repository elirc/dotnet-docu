using NetDocu.Domain.Common;

namespace NetDocu.Domain.Documents;

public sealed class Document : AuditableEntity
{
    private Document() { }

    public Document(Guid ownerId, string fileName, string contentType, long sizeBytes, string storageKey, string checksum)
    {
        OwnerId = ownerId;
        FileName = fileName;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        StorageKey = storageKey;
        Checksum = checksum;
    }

    public Guid OwnerId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public string StorageKey { get; private set; } = string.Empty;
    public string Checksum { get; private set; } = string.Empty;
}
