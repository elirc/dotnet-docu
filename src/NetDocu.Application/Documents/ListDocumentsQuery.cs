using MediatR;
using Microsoft.EntityFrameworkCore;
using NetDocu.Application.Abstractions;
using NetDocu.Application.Common;

namespace NetDocu.Application.Documents;

public sealed record ListDocumentsQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    string? SortBy = "uploadedAt",
    string? SortDirection = "desc") : IRequest<PagedResult<DocumentSummary>>;

public sealed class ListDocumentsQueryHandler(IAppDbContext dbContext, ICurrentUser currentUser) : IRequestHandler<ListDocumentsQuery, PagedResult<DocumentSummary>>
{
    public async Task<PagedResult<DocumentSummary>> Handle(ListDocumentsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var query = dbContext.Documents
            .AsNoTracking()
            .Where(document => document.OwnerId == currentUser.UserId && !document.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(document => document.FileName.ToLower().Contains(search));
        }

        query = (request.SortBy?.ToLowerInvariant(), request.SortDirection?.ToLowerInvariant()) switch
        {
            ("name", "asc") => query.OrderBy(document => document.FileName),
            ("name", _) => query.OrderByDescending(document => document.FileName),
            ("size", "asc") => query.OrderBy(document => document.SizeBytes),
            ("size", _) => query.OrderByDescending(document => document.SizeBytes),
            ("uploadedat", "asc") => query.OrderBy(document => document.CreatedAt),
            _ => query.OrderByDescending(document => document.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var documents = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = documents
            .Select(document => new DocumentSummary(document.Id, document.FileName, document.CreatedAt, "You", FormatSize(document.SizeBytes)))
            .ToList();

        return new PagedResult<DocumentSummary>(items, page, pageSize, totalCount);
    }

    private static string FormatSize(long bytes) => bytes < 1024 ? $"{bytes} B" : $"{bytes / 1024d:0.#} KB";
}
