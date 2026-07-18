using MediatR;
using Microsoft.EntityFrameworkCore;
using NetDocu.Application.Abstractions;
using NetDocu.Application.Common;
using NetDocu.Domain.Envelopes;

namespace NetDocu.Application.Envelopes;

public sealed record ListEnvelopesQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    string? Status = null,
    string? SortBy = "updatedAt",
    string? SortDirection = "desc") : IRequest<PagedResult<EnvelopeSummary>>;

public sealed class ListEnvelopesQueryHandler(IAppDbContext dbContext, ICurrentUser currentUser) : IRequestHandler<ListEnvelopesQuery, PagedResult<EnvelopeSummary>>
{
    public async Task<PagedResult<EnvelopeSummary>> Handle(ListEnvelopesQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var query = dbContext.Envelopes
            .AsNoTracking()
            .Include(envelope => envelope.Recipients)
            .ThenInclude(recipient => recipient.Fields)
            .Where(envelope => envelope.OwnerId == currentUser.UserId && !envelope.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(envelope => envelope.Subject.ToLower().Contains(search));
        }

        if (Enum.TryParse<EnvelopeStatus>(request.Status, ignoreCase: true, out var status))
        {
            query = query.Where(envelope => envelope.Status == status);
        }

        query = (request.SortBy?.ToLowerInvariant(), request.SortDirection?.ToLowerInvariant()) switch
        {
            ("subject", "asc") => query.OrderBy(envelope => envelope.Subject),
            ("subject", _) => query.OrderByDescending(envelope => envelope.Subject),
            ("createdat", "asc") => query.OrderBy(envelope => envelope.CreatedAt),
            ("createdat", _) => query.OrderByDescending(envelope => envelope.CreatedAt),
            ("updatedat", "asc") => query.OrderBy(envelope => envelope.UpdatedAt ?? envelope.CreatedAt),
            _ => query.OrderByDescending(envelope => envelope.UpdatedAt ?? envelope.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var envelopes = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = envelopes.Select(envelope => EnvelopeProjector.ToSummary(envelope, "Attached document")).ToList();
        return new PagedResult<EnvelopeSummary>(items, page, pageSize, totalCount);
    }
}
