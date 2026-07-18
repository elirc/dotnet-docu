# Performance Thinking

Performance work starts with measurement. In this repo, the likely hotspots are query shape, document storage, and frontend render/state drift.

| Hotspot | Evidence | What to measure | Likely improvement |
| --- | --- | --- | --- |
| Envelope search | [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L29-L54) | SQL, index use, count latency | Provider-specific search, normalized column, full-text index. |
| Eager loading recipients/fields | [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L23-L27) | Generated SQL size and row duplication | Projection-only query or split query. |
| JWT validation and Identity lookup | [IdentityService.RefreshAsync](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L51-L62) | Refresh endpoint DB lookup time | Token hash lookup strategy and index. |
| Signing page local state | [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L17-L36) | Render count during field changes | Memoize field controls only after measurement. |

Senior rule: never add Redis because it exists in compose. Add caching only after naming the data owner, invalidation trigger, stale-data tolerance, and rollback plan.
