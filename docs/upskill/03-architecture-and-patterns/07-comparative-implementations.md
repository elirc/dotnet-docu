# Comparative Implementations

## Comparison 1: Controllers Plus MediatR Vs Minimal APIs

**The decision this repo made:** Controllers delegate to MediatR handlers, for example [EnvelopesController.Create](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L26-L28).  
**The alternative:** Minimal APIs with endpoint groups.

```csharp
// Illustrative: not from this repo
group.MapPost("/envelopes", async (CreateEnvelopeCommand command, ISender sender, CancellationToken ct) =>
    Results.Ok(await sender.Send(command, ct)));
```

| Dimension | This repo's choice | Alternative |
| --- | --- | --- |
| Complexity / ceremony | More files and attributes. | Less ceremony, more inline endpoint setup. |
| Testability | Handler tests can ignore HTTP. | Handler tests still possible if MediatR remains. |
| Performance characteristics | Controller overhead is negligible here. | Slightly leaner pipeline, not a meaningful bottleneck for this app. |
| Coupling & blast radius | Route attributes near methods. | Route groups centralize conventions. |
| Failure modes unique to it | Controllers can become anemic pass-through clutter. | Endpoint lambdas can become unreadable transaction scripts. |
| Migration cost in this repo | Medium: four controllers plus Swagger conventions. | Medium: endpoint groups and auth metadata need care. |

**What each choice commits you to / who pays:** Controllers commit maintainers to file-per-resource convention. Minimal APIs commit maintainers to discipline around endpoint grouping and handler extraction.  
**Verdict for this repo:** Defensible. The repo is a teaching lab and controllers make route discovery obvious.  
**Switch signal:** Revisit if controllers stay pure one-line wrappers and route metadata becomes repetitive.  
**Drill:** Convert only `DashboardController.Get` on paper. Name the auth, route, and OpenAPI details you must preserve.

## Comparison 2: Direct DbContext In Handlers Vs Repository Layer

**The decision this repo made:** Application handlers depend on `IAppDbContext`, then query EF directly, as in [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L17-L58).  
**The alternative:** Repository interfaces such as `IEnvelopeRepository`.

```csharp
// Illustrative: not from this repo
public interface IEnvelopeRepository
{
    Task<PagedResult<EnvelopeSummary>> ListForOwnerAsync(Guid ownerId, EnvelopeListSpec spec, CancellationToken ct);
}
```

| Dimension | This repo's choice | Alternative |
| --- | --- | --- |
| Complexity / ceremony | Low. Handlers show query shape directly. | More interfaces, implementations, and test doubles. |
| Testability | Integration tests are more honest than mocks. | Unit tests can mock repository behavior, sometimes too easily. |
| Performance characteristics | Query tuning is visible where behavior lives. | Repository can hide inefficient includes or N+1s. |
| Coupling & blast radius | Application knows EF concepts like `Include` and `AsNoTracking`. | Repository hides EF but creates a new abstraction contract. |
| Failure modes unique to it | Handlers can accumulate complex query logic. | Generic repositories become lowest-common-denominator APIs. |
| Migration cost in this repo | Low to medium. Replace `IAppDbContext` usage handler by handler. | Initial abstraction cost paid upfront. |

**What each choice commits you to / who pays:** Direct DbContext makes application developers responsible for EF literacy. Repository makes maintainers pay abstraction cost and keep it expressive.  
**Verdict for this repo:** Right call for current size. The query count is small and EF behavior is important for learners to see.  
**Switch signal:** Revisit when multiple handlers duplicate the same query shape or when persistence swaps become realistic.  
**Migration drill:** Pick envelope listing. Step 1: write characterization tests for page/filter/sort. Step 2: introduce `IEnvelopeReadStore` for only list behavior. Step 3: move query code behind it. Step 4: keep old handler shape. Step 5: rollback by deleting the interface and restoring direct query. Self-grade: Basic lists steps; Solid includes tests; Strong includes rollback and performance comparison.

## Comparison 3: JWT Local Storage Vs Cookie Auth

**The decision this repo made:** Frontend stores an access token in localStorage via [sessionStore](../../../frontend/src/api/client.ts#L10-L17), and backend validates JWT bearer tokens in [Program](../../../src/NetDocu.Api/Program.cs#L26-L41).  
**The alternative:** Secure, HTTP-only, SameSite cookies with CSRF protection.

```csharp
// Illustrative: not from this repo
builder.Services.AddAuthentication().AddCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
```

| Dimension | This repo's choice | Alternative |
| --- | --- | --- |
| Complexity / ceremony | Simple for SPA fetch calls. | Requires cookie settings, CSRF design, same-site thinking. |
| Testability | Easy to set Authorization header in tests. | Browser-oriented tests become more realistic. |
| Performance characteristics | Stateless validation until refresh. | Server may need session or ticket considerations. |
| Coupling & blast radius | Client owns token storage and refresh strategy. | Server owns cookie security posture. |
| Failure modes unique to it | XSS can read localStorage token. | CSRF if SameSite/anti-forgery are wrong. |
| Migration cost in this repo | Medium: frontend auth provider, API auth config, tests. | Medium plus browser E2E needed. |

**What each choice commits you to / who pays:** JWT localStorage makes frontend code responsible for token lifecycle. Cookie auth makes backend responsible for browser security details.  
**Verdict for this repo:** Defensible for an API-first scaffold, questionable for a document-signing product.  
**Switch signal:** Revisit before handling real documents or PII.  
**Drill:** Design refresh-token handling in the current frontend without changing backend behavior.

## Comparison 4: Exceptions To ProblemDetails Vs Result Types

**The decision this repo made:** Exceptions are mapped centrally by [ApiExceptionMiddleware](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L21-L55).  
**The alternative:** Handlers return explicit `Result<T>` values.

```csharp
// Illustrative: not from this repo
public sealed record Result<T>(T? Value, string? Error, int StatusCode);
```

| Dimension | This repo's choice | Alternative |
| --- | --- | --- |
| Complexity / ceremony | Low in handlers; failures throw. | More explicit return plumbing. |
| Testability | Tests assert exceptions or HTTP shape. | Tests assert typed errors without throwing. |
| Performance characteristics | Exceptions are expensive if used for expected control flow. | Result objects allocate but avoid exception paths. |
| Coupling & blast radius | Middleware owns HTTP mapping. | Application may learn HTTP-ish status concepts. |
| Failure modes unique to it | Missing exception mapping leaks 500s. | Callers forget to check result and continue. |
| Migration cost in this repo | Medium: validators/domain exceptions/handlers need conventions. | Medium-high if applied everywhere. |

**What each choice commits you to / who pays:** Exceptions commit maintainers to complete mapping and tests for error shape. Result types commit every caller to explicit branching.  
**Verdict for this repo:** Defensible, but validation error detail should be improved.  
**Switch signal:** Revisit if domain/application errors become common expected outcomes rather than exceptional paths.  
**Drill:** Rewrite `SendEnvelopeCommandHandler` on paper as a result-returning handler.
