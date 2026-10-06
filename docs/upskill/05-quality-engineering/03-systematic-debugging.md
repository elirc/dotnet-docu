# Systematic Debugging

Debugging loop: reproduce, narrow the layer, hypothesize, test cheaply, fix root cause, add regression coverage.

## Scenario: Signing Returns Conflict

**Reproduction:** Send a sign request with one required field omitted.  
**First question:** Is failure in API binding, handler mapping, or domain invariant?  
**Narrowing path:** Start at [EnvelopesController.Sign](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L38-L40), step into [SignEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/SignEnvelopeCommand.cs#L23-L45), then [Recipient.Sign](../../../src/NetDocu.Domain/Envelopes/Recipient.cs#L43-L66).  
**Useful probes:** Breakpoint on `_fields.Any(field => field.Required && !field.IsComplete)`.  
**Likely root causes:** Client sent wrong field id; field value blank; server selected unexpected recipient.  
**Regression test to add:** API test omitting date field expects 409 problem details.  
**Senior lesson:** Validate identity and field ownership before mutating aggregate state.

## Scenario: List Search Is Slow

**Reproduction:** Seed many envelopes and call `?search=nda`.  
**First question:** Is latency from DB query, projection, or network?  
**Narrowing path:** Inspect [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L29-L54).  
**Useful probes:** EF query logging, `EXPLAIN`, query timing around `CountAsync` and `ToListAsync`.  
**Likely root causes:** `ToLower().Contains` prevents efficient index use; count and page are separate queries.  
**Regression test to add:** Performance smoke or query-plan check in a larger suite.  
**Senior lesson:** Search syntax is an architecture decision because it commits you to an index strategy.

## Scenario: Frontend Shows Signed But Server Rejects

**Reproduction:** You cannot do this from the UI: the Complete button is disabled until every field has a `signedValue` (`SigningPage.tsx:21,53`). Reproduce with a direct `POST /api/v1/envelopes/{id}/sign` whose `fields` array omits the date field.  
**First question:** Is UI state complete or server invariant failing?  
**Narrowing path:** Check `allSigned` in [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L21-L25), then [api.signEnvelope](../../../frontend/src/api/client.ts#L53-L55).  
**Useful probes:** Browser network panel, React Query devtools, server problem details.  
**Likely root causes:** Client field list stale; mock and live API differ; date field not populated.  
**Regression test to add:** Component or E2E test requiring all fields before enabling button.  
**Senior lesson:** The UI may prevent mistakes, but the server must enforce truth.

## Scenario: Build Passes But Architecture Is Leaking

**Reproduction:** Add an Infrastructure reference to Domain in a scratch branch.  
**First question:** Is this caught by compile, architecture tests, or review?  
**Answer to verify statically:** compile. `NetDocu.Infrastructure.csproj:5` already references Domain, so the new edge is a circular project reference and the build fails before `LayerDependencyTests` can run. The leak that actually gets through is semantic: Application references `Microsoft.EntityFrameworkCore` (`NetDocu.Application.csproj:11`) and exposes `DbSet<T>` from `IAppDbContext`, which no current test forbids.  
**Narrowing path:** Read [LayerDependencyTests](../../../tests/NetDocu.ArchitectureTests/LayerDependencyTests.cs#L8-L36).  
**Useful probes:** `dotnet test --filter LayerDependencyTests`.  
**Likely root causes:** Project reference was added casually; static guard missing semantic rule.  
**Regression test to add:** If you want a guard that adds value, assert that `NetDocu.Domain` references no `Microsoft.EntityFrameworkCore` assembly, or decide explicitly that Application may.  
**Senior lesson:** Architecture tests catch dependency direction, not bad abstractions.

## Scenario: Error Response Missing Field Detail

**Reproduction:** Post invalid create-envelope body.  
**First question:** Did FluentValidation run and how was it serialized?  
**Narrowing path:** [ValidationBehavior](../../../src/NetDocu.Application/Common/ValidationBehavior.cs#L7-L30) throws, [ApiExceptionMiddleware](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L23-L31) flattens.  
**Useful probes:** HTTP response body, middleware breakpoint.  
**Likely root causes:** Middleware stores all failures in `detail` instead of `errors` extension.  
**Regression test to add:** Validation failure returns `application/problem+json` with field names.  
**Senior lesson:** Error UX is an API contract.
