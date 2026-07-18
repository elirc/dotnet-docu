using MediatR;
using Microsoft.EntityFrameworkCore;
using NetDocu.Application.Abstractions;
using NetDocu.Domain.Audit;
using NetDocu.Domain.Envelopes;

namespace NetDocu.Application.Envelopes;

public sealed record SendEnvelopeCommand(Guid Id) : IRequest<EnvelopeDetail>;

public sealed class SendEnvelopeCommandHandler(
    IAppDbContext dbContext,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IRequestHandler<SendEnvelopeCommand, EnvelopeDetail>
{
    public async Task<EnvelopeDetail> Handle(SendEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var envelope = await dbContext.Envelopes
            .Include(item => item.Recipients)
            .ThenInclude(recipient => recipient.Fields)
            .SingleOrDefaultAsync(item => item.Id == request.Id && item.OwnerId == currentUser.UserId && !item.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Envelope was not found.");

        envelope.Send(clock.UtcNow);
        dbContext.AuditEvents.Add(new AuditEvent(currentUser.UserId, "envelope.sent", nameof(Envelope), envelope.Id, envelope.Subject, currentUser.CorrelationId));
        await dbContext.SaveChangesAsync(cancellationToken);

        return EnvelopeProjector.ToDetail(envelope, "Attached document");
    }
}
