using Microsoft.EntityFrameworkCore;
using NetDocu.Domain.Audit;
using NetDocu.Domain.Documents;
using NetDocu.Domain.Envelopes;

namespace NetDocu.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Document> Documents { get; }
    DbSet<Envelope> Envelopes { get; }
    DbSet<AuditEvent> AuditEvents { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
