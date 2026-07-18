using FluentValidation;
using MediatR;
using NetDocu.Application.Abstractions;
using NetDocu.Domain.Audit;
using NetDocu.Domain.Envelopes;

namespace NetDocu.Application.Envelopes;

public sealed record CreateRecipientRequest(string Name, string Email, int RoutingOrder);

public sealed record CreateEnvelopeCommand(string Subject, string? Message, Guid DocumentId, IReadOnlyList<CreateRecipientRequest> Recipients) : IRequest<EnvelopeDetail>;

public sealed class CreateEnvelopeCommandValidator : AbstractValidator<CreateEnvelopeCommand>
{
    public CreateEnvelopeCommandValidator()
    {
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(240);
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Recipients).NotEmpty();
        RuleForEach(x => x.Recipients).ChildRules(recipient =>
        {
            recipient.RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
            recipient.RuleFor(x => x.Email).NotEmpty().EmailAddress();
            recipient.RuleFor(x => x.RoutingOrder).GreaterThan(0);
        });
    }
}

public sealed class CreateEnvelopeCommandHandler(
    IAppDbContext dbContext,
    ICurrentUser currentUser) : IRequestHandler<CreateEnvelopeCommand, EnvelopeDetail>
{
    public async Task<EnvelopeDetail> Handle(CreateEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var envelope = new Envelope(currentUser.UserId, request.Subject, request.Message);
        envelope.AttachDocument(request.DocumentId);

        foreach (var recipientRequest in request.Recipients.OrderBy(item => item.RoutingOrder))
        {
            var recipient = envelope.AddRecipient(recipientRequest.Name, recipientRequest.Email, recipientRequest.RoutingOrder);
            recipient.AddField(request.DocumentId, SignatureFieldType.Signature, 1, 62, 68, 20, 8, true);
            recipient.AddField(request.DocumentId, SignatureFieldType.DateSigned, 1, 62, 78, 16, 5, true);
        }

        dbContext.Envelopes.Add(envelope);
        dbContext.AuditEvents.Add(new AuditEvent(currentUser.UserId, "envelope.created", nameof(Envelope), envelope.Id, envelope.Subject, currentUser.CorrelationId));
        await dbContext.SaveChangesAsync(cancellationToken);

        return EnvelopeProjector.ToDetail(envelope, "Attached document");
    }
}
