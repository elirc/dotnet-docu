# Pattern Catalog

## Pattern: Thin Controller, Application Handler

**Problem:** HTTP concerns should not absorb business logic.  
**General shape:** Controller binds request and delegates to MediatR. Handler coordinates domain, persistence, and side effects.  
**Real example:** [EnvelopesController.Create](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L26-L28) delegates to [CreateEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L29-L51).  
**Why it works:** The HTTP route can change without moving domain rules.  
**Failure modes:** Handlers become transaction scripts with hidden business rules; controllers may still leak authorization shortcuts.  
**Use when:** A request has meaningful orchestration or validation.  
**Avoid when:** The endpoint is pure health/static metadata and a minimal endpoint would be clearer.  
**Drill:** Move one validation rule from handler to domain on paper and explain what improves.

## Pattern: Aggregate Enforces State Transition

**Problem:** A signing workflow has invalid states that should be impossible to persist.  
**General shape:** Entity methods validate invariants before changing state.  
**Real example:** [Envelope.Send](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L80) and [Envelope.CompleteRecipient](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L82-L101).  
**Why it works:** Every caller must pass through the same transition rules.  
**Failure modes:** Domain can only enforce what it knows; it cannot prove document ownership.  
**Use when:** The rule is true regardless of API, UI, or job entry point.  
**Avoid when:** The rule depends on infrastructure, tenant membership, or current user policy.  
**Drill:** Add a "decline" transition on paper and name every invalid prior state.

## Pattern: FluentValidation For Request Shape

**Problem:** Requests need consistent syntactic validation before handlers run.  
**General shape:** A validator class sits next to the command and a MediatR pipeline runs it.  
**Real example:** [CreateEnvelopeCommandValidator](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L13-L27) and [ValidationBehavior](../../../src/NetDocu.Application/Common/ValidationBehavior.cs#L7-L30).  
**Why it works:** Handlers receive structurally valid commands.  
**Failure modes:** Validation can drift from domain invariants; flattened errors weaken client UX.  
**Use when:** You validate DTO shape, max lengths, required fields, and basic formats.  
**Avoid when:** You need aggregate state or database facts; put those in domain/application logic.  
**Drill:** Classify each create-envelope rule as syntax, policy, or invariant.

## Pattern: EF Core Mapping With Private Collections

**Problem:** Domain collections should not be arbitrary public mutable lists.  
**General shape:** Entity keeps private fields; EF is configured to use field access.  
**Real example:** [Envelope private collections](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L5-L8) and [AppDbContext.ConfigureEnvelope](../../../src/NetDocu.Infrastructure/Persistence/AppDbContext.cs#L44-L72).  
**Why it works:** Domain methods control mutation while EF still persists relationships.  
**Failure modes:** Mapping becomes fragile; tests should cover materialization and includes.  
**Use when:** Aggregate invariants depend on controlled collection mutation.  
**Avoid when:** The entity is simple CRUD with no collection invariants.  
**Drill:** Explain why `Recipients` returns `IReadOnlyCollection`.

## Pattern: Query Object Returns PagedResult

**Problem:** List endpoints need bounded result sets and stable contracts.  
**General shape:** Query record captures page/filter/sort; handler returns `PagedResult<T>`.  
**Real example:** [ListEnvelopesQuery](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L9-L15) and [PagedResult](../../../src/NetDocu.Application/Common/PagedResult.cs#L3-L9).  
**Why it works:** API defaults become explicit and testable.  
**Failure modes:** Search can be unindexed; count plus page can be expensive.  
**Use when:** Returning a collection from persistent storage.  
**Avoid when:** Streaming, exports, or real-time feeds need different contracts.  
**Drill:** Add `sortBy=status` in a scratch branch and write the expected query behavior.

## Pattern: Mock-First Frontend API Client

**Problem:** Frontend needs to run before backend data is always available.  
**General shape:** Use live `fetch` only when `VITE_API_URL` exists; otherwise use in-memory mock state.  
**Real example:** [request](../../../frontend/src/api/client.ts#L19-L38) and [mockRequest](../../../frontend/src/api/client.ts#L109-L179).  
**Why it works:** UI development is decoupled from backend startup.  
**Failure modes:** Mock behavior drifts from server behavior; auth flow ignores refresh tokens.  
**Use when:** Early product scaffolding and demos.  
**Avoid when:** Contract correctness matters; replace with generated clients or contract tests.  
**Drill:** Compare mock `AuthResponse` to real [AuthResponse](../../../src/NetDocu.Application/Auth/AuthModels.cs#L3-L5).  
**Check:** the mock returns `{ token, user }` (`client.ts:114-121`); the server returns `Token`, `RefreshToken`, `User` (`AuthModels.cs:5`). Status drifts too: the frontend `EnvelopeStatus` type (`frontend/src/api/types.ts:1`) allows `viewed` and `declined` but not `voided`, while the server lowercases its enum Draft/Sent/Completed/Voided (`EnvelopeStatus.cs`, `EnvelopeDtos.cs:33`). The dashboard mock's `awaitingMe` counts `viewed` envelopes (`client.ts:126`), a state the live API never returns.

## Pattern: Correlation ID Middleware

**Problem:** A failing request needs a stable id across logs and API error responses.  
**General shape:** Middleware reads or creates an id, assigns `TraceIdentifier`, returns it in a header.  
**Real example:** [CorrelationIdMiddleware](../../../src/NetDocu.Api/Services/CorrelationIdMiddleware.cs#L5-L14).  
**Why it works:** The error middleware can include the same id in problem details.  
**Failure modes:** Background jobs need the id propagated separately.  
**Use when:** Any API with logs or distributed traces.  
**Avoid when:** Never. The question is how far to propagate it.  
**Drill:** Follow where `currentUser.CorrelationId` is written to audit events in [CreateEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L45-L47).

## Pattern: Architecture Guard Test

**Problem:** Layering rules regress silently as projects grow.  
**General shape:** Tests inspect assembly references and reject outward dependencies.  
**Real example:** [LayerDependencyTests](../../../tests/NetDocu.ArchitectureTests/LayerDependencyTests.cs#L8-L36).  
**Why it works:** It turns architecture into an executable guardrail.  
**Failure modes:** It checks project references, not semantic leaks or DTO coupling.  
**Use when:** Clean architecture or modular monolith boundaries matter.  
**Avoid when:** Never as a substitute for review; it is a tripwire, not judgment.  
**Drill:** Propose one semantic boundary leak this test would not catch.  
**Check:** one that exists today: `IAppDbContext` (`Application/Abstractions/IAppDbContext.cs`) exposes EF `DbSet<T>`, so Application depends on `Microsoft.EntityFrameworkCore` (`NetDocu.Application.csproj:11`). The test only rejects references to the three sibling projects.
