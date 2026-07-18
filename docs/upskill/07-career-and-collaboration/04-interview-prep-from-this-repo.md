# Interview Prep From This Repo

Use these questions as mock interview prompts. Answer with code anchors, tradeoffs, and tests.

## C# And .NET Runtime

| Question | Junior answer | Mid-level adds | Senior includes |
| --- | --- | --- | --- |
| What does `async Task` buy us in handlers like [CreateEnvelopeCommandHandler.Handle](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L33-L50)? | It lets DB calls run asynchronously. | It frees request threads during I/O and propagates cancellation. | It also commits us to avoiding sync-over-async and to designing transaction boundaries around awaited side effects. |
| Why are records used for commands like [CreateEnvelopeCommand](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L9-L11)? | They are concise DTOs. | They give immutable-ish value semantics and model binding shape. | They clarify contracts, but don't replace validation or domain invariants. |
| What is the risk of LINQ deferred execution in [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L23-L54)? | Query runs later. | Composition stays SQL-side until `CountAsync`/`ToListAsync`. | Small expression changes can alter SQL, indexes, and latency. |

## ASP.NET Core, EF Core, React

| Question | Junior answer | Mid-level adds | Senior includes |
| --- | --- | --- | --- |
| Defend controllers plus MediatR over minimal APIs here. | Controllers are familiar. | Handlers are testable and keep HTTP thin. | For this small repo, it is defensible, but if controllers remain one-line wrappers, endpoint groups may reduce ceremony. |
| Why is [AppDbContext.ConfigureEnvelope](../../../src/NetDocu.Infrastructure/Persistence/AppDbContext.cs#L44-L72) important? | It maps envelopes. | It maps private collections and cascade relationships. | Mapping is part of aggregate design; tests should verify materialization, not just compile. |
| Why does [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L17-L31) copy server fields into local state? | To edit them. | It allows interactive placement/signing before mutation. | It creates stale-state risk; server must validate field ids and required completion. |

## Design Tradeoff Questions From Comparison Cards

1. This repo uses direct `IAppDbContext` in handlers rather than repositories. Defend that choice using [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L17-L58). Senior answer: direct EF is appropriate at current size, but duplicate query specs or persistence replacement would trigger a read-store abstraction.
2. This repo stores JWTs in localStorage. Defend or reject that for a signing product using [sessionStore](../../../frontend/src/api/client.ts#L10-L17). Senior answer: okay for scaffold, weak for real documents; discuss XSS, cookies, CSRF, refresh lifecycle.
3. This repo maps exceptions to problem details centrally. Defend that using [ApiExceptionMiddleware](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L21-L55). Senior answer: central mapping is clean, but expected validation outcomes need structured field errors and tests.

## Debugging Prompts

| Prompt | Strong answer includes |
| --- | --- |
| A user reports "I clicked complete signing and got a conflict." | Reproduce with missing field, inspect client payload, step through [Recipient.Sign](../../../src/NetDocu.Domain/Envelopes/Recipient.cs#L43-L66), add regression test. |
| Envelope list is slow with search. | Measure SQL, inspect [search/sort code](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L29-L54), discuss index strategy. |
| Frontend works in mock mode but fails live. | Compare [mockRequest](../../../frontend/src/api/client.ts#L109-L179) to backend DTOs and HTTP routes. |

## Behavioral Prompts

| Prompt | What senior includes |
| --- | --- |
| Tell me about a safe first contribution here. | Small blast radius, tests, rollback, docs. Example: field-level validation problem details. |
| How would you review a PR adding recipient signing links? | Threat model, token expiry, audit trail, idempotency, tests, migration, user privacy. |
| What would you prioritize in the first month owning this repo? | Authorization depth, error contracts, observability exporter, unit tests for domain, contract tests for frontend/live API. |
