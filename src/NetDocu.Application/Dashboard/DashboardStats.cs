using MediatR;
using Microsoft.EntityFrameworkCore;
using NetDocu.Application.Abstractions;
using NetDocu.Domain.Envelopes;

namespace NetDocu.Application.Dashboard;

public sealed record DashboardStats(int AwaitingMe, int InFlight, int CompletedThisMonth, int DraftCount);

public sealed record GetDashboardQuery : IRequest<DashboardStats>;

public sealed class GetDashboardQueryHandler(IAppDbContext dbContext, ICurrentUser currentUser) : IRequestHandler<GetDashboardQuery, DashboardStats>
{
    public async Task<DashboardStats> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var startOfMonth = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var query = dbContext.Envelopes.AsNoTracking().Where(item => item.OwnerId == currentUser.UserId && !item.IsDeleted);

        return new DashboardStats(
            AwaitingMe: await query.CountAsync(item => item.Status == EnvelopeStatus.Sent, cancellationToken),
            InFlight: await query.CountAsync(item => item.Status == EnvelopeStatus.Sent, cancellationToken),
            CompletedThisMonth: await query.CountAsync(item => item.Status == EnvelopeStatus.Completed && item.CompletedAt >= startOfMonth, cancellationToken),
            DraftCount: await query.CountAsync(item => item.Status == EnvelopeStatus.Draft, cancellationToken));
    }
}
