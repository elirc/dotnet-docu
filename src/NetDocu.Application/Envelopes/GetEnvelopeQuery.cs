using MediatR;
using Microsoft.EntityFrameworkCore;
using NetDocu.Application.Abstractions;

namespace NetDocu.Application.Envelopes;

public sealed record GetEnvelopeQuery(Guid Id) : IRequest<EnvelopeDetail>;

public sealed class GetEnvelopeQueryHandler(IAppDbContext dbContext, ICurrentUser currentUser) : IRequestHandler<GetEnvelopeQuery, EnvelopeDetail>
{
    public async Task<EnvelopeDetail> Handle(GetEnvelopeQuery request, CancellationToken cancellationToken)
    {
        var envelope = await dbContext.Envelopes
            .AsNoTracking()
            .Include(item => item.Recipients)
            .ThenInclude(recipient => recipient.Fields)
            .SingleOrDefaultAsync(item => item.Id == request.Id && item.OwnerId == currentUser.UserId && !item.IsDeleted, cancellationToken)
            ?? throw new KeyNotFoundException("Envelope was not found.");

        return EnvelopeProjector.ToDetail(envelope, "Attached document");
    }
}
