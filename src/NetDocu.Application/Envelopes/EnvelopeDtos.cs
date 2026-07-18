using NetDocu.Domain.Envelopes;

namespace NetDocu.Application.Envelopes;

public sealed record RecipientDto(Guid Id, string Name, string Email, string Role, string Status);

public sealed record SignatureFieldDto(Guid Id, string Label, Guid RecipientId, int Page, decimal X, decimal Y, string? SignedValue);

public sealed record TimelineEventDto(Guid Id, string Label, string Description, DateTimeOffset At);

public sealed record EnvelopeSummary(
    Guid Id,
    string Subject,
    string DocumentName,
    string Status,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<RecipientDto> Recipients);

public sealed record EnvelopeDetail(
    Guid Id,
    string Subject,
    string DocumentName,
    string Status,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<RecipientDto> Recipients,
    string? Message,
    DateTimeOffset CreatedAt,
    IReadOnlyList<TimelineEventDto> Timeline,
    IReadOnlyList<SignatureFieldDto> Fields);

public static class EnvelopeMapping
{
    public static string ToApiStatus(this EnvelopeStatus status) => status.ToString().ToLowerInvariant();
    public static string ToApiStatus(this RecipientStatus status) => status.ToString().ToLowerInvariant();
}
