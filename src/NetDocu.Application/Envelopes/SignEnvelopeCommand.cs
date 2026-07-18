using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NetDocu.Application.Abstractions;
using NetDocu.Domain.Audit;
using NetDocu.Domain.Envelopes;

namespace NetDocu.Application.Envelopes;

public sealed record SignFieldRequest(Guid Id, string? SignedValue, string? Label);

public sealed record SignEnvelopeCommand(Guid Id, IReadOnlyList<SignFieldRequest> Fields) : IRequest<EnvelopeDetail>;

public sealed class SignEnvelopeCommandValidator : AbstractValidator<SignEnvelopeCommand>
{
    public SignEnvelopeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Fields).NotEmpty();
    }
}

public sealed class SignEnvelopeCommandHandler(
    IAppDbContext dbContext,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IRequestHandler<SignEnvelopeCommand, EnvelopeDetail>
{
    public async Task<EnvelopeDetail> Handle(SignEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var envelope = await dbContext.Envelopes
            .Include(item => item.Recipients)
            .ThenInclude(recipient => recipient.Fields)
            .SingleOrDefaultAsync(item => item.Id == request.Id && item.OwnerId == currentUser.UserId && !item.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Envelope was not found.");

        var firstRecipient = envelope.Recipients.OrderBy(item => item.RoutingOrder).FirstOrDefault(item => item.Status != RecipientStatus.Signed)
            ?? throw new InvalidOperationException("Envelope is already complete.");

        var values = request.Fields.ToDictionary(item => item.Id, item => item.SignedValue ?? item.Label ?? "Signed");
        envelope.CompleteRecipient(firstRecipient.Id, values, clock.UtcNow);
        dbContext.AuditEvents.Add(new AuditEvent(currentUser.UserId, "envelope.signed", nameof(Envelope), envelope.Id, firstRecipient.Email, currentUser.CorrelationId));
        await dbContext.SaveChangesAsync(cancellationToken);

        return EnvelopeProjector.ToDetail(envelope, "Attached document");
    }
}
