namespace NetDocu.Application.Abstractions;

public interface IFileStorage
{
    Task<StoredFile> SaveAsync(string fileName, string contentType, Stream content, CancellationToken cancellationToken);
}

public sealed record StoredFile(string StorageKey, string Checksum, long SizeBytes);
