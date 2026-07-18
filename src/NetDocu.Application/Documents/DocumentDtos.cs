namespace NetDocu.Application.Documents;

public sealed record DocumentSummary(Guid Id, string Name, DateTimeOffset UploadedAt, string Owner, string Size);
