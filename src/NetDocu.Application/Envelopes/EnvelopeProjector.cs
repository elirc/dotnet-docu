using NetDocu.Domain.Envelopes;

namespace NetDocu.Application.Envelopes;

public static class EnvelopeProjector
{
    public static EnvelopeSummary ToSummary(Envelope envelope, string documentName) =>
        new(
            envelope.Id,
            envelope.Subject,
            documentName,
            envelope.Status.ToApiStatus(),
            envelope.UpdatedAt ?? envelope.CreatedAt,
            envelope.Recipients.OrderBy(item => item.RoutingOrder).Select(ToRecipient).ToList());

    public static EnvelopeDetail ToDetail(Envelope envelope, string documentName)
    {
        var timeline = new List<TimelineEventDto>
        {
            new(Guid.NewGuid(), "Envelope created", "The sender prepared the envelope.", envelope.CreatedAt)
        };

        if (envelope.SentAt is { } sentAt)
        {
            timeline.Add(new TimelineEventDto(Guid.NewGuid(), "Envelope sent", "Recipients were invited to sign.", sentAt));
        }

        if (envelope.CompletedAt is { } completedAt)
        {
            timeline.Add(new TimelineEventDto(Guid.NewGuid(), "Envelope completed", "All required recipients signed.", completedAt));
        }

        return new EnvelopeDetail(
            envelope.Id,
            envelope.Subject,
            documentName,
            envelope.Status.ToApiStatus(),
            envelope.UpdatedAt ?? envelope.CreatedAt,
            envelope.Recipients.OrderBy(item => item.RoutingOrder).Select(ToRecipient).ToList(),
            envelope.Message,
            envelope.CreatedAt,
            timeline,
            envelope.Recipients.SelectMany(recipient => recipient.Fields.Select(field => new SignatureFieldDto(
                field.Id,
                field.Type == SignatureFieldType.DateSigned ? "Date" : field.Type.ToString(),
                recipient.Id,
                field.PageNumber,
                field.X,
                field.Y,
                field.Value))).ToList());
    }

    private static RecipientDto ToRecipient(Recipient recipient) =>
        new(recipient.Id, recipient.Name, recipient.Email, "signer", recipient.Status.ToApiStatus());
}
