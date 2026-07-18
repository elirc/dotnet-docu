using System.Security.Cryptography;
using NetDocu.Application.Abstractions;

namespace NetDocu.Infrastructure.Services;

public sealed class LocalFileStorage : IFileStorage
{
    public async Task<StoredFile> SaveAsync(string fileName, string contentType, Stream content, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory("storage");
        var storageKey = Path.Combine("storage", $"{Guid.NewGuid():N}-{Path.GetFileName(fileName)}");
        await using var file = File.Create(storageKey);
        await content.CopyToAsync(file, cancellationToken);

        file.Position = 0;
        var checksum = Convert.ToHexString(await SHA256.HashDataAsync(file, cancellationToken)).ToLowerInvariant();
        return new StoredFile(storageKey, checksum, file.Length);
    }
}
