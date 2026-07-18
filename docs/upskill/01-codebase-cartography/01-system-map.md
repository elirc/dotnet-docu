# System Map

## Project Graph

| Project | Owns | Must not own | Anchors |
| --- | --- | --- | --- |
| `NetDocu.Api` | HTTP pipeline, controllers, auth middleware, Swagger, health checks | Domain rules, EF mappings | [Program](../../../src/NetDocu.Api/Program.cs#L14-L95), [EnvelopesController](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L9-L43) |
| `NetDocu.Application` | Commands, queries, validation, orchestration contracts | ASP.NET request details, EF provider configuration | [CreateEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L29-L51), [ValidationBehavior](../../../src/NetDocu.Application/Common/ValidationBehavior.cs#L7-L30) |
| `NetDocu.Domain` | Entities, invariants, state transitions | Persistence, current user, HTTP, Identity | [Envelope](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L5-L113), [Recipient](../../../src/NetDocu.Domain/Envelopes/Recipient.cs#L5-L67) |
| `NetDocu.Infrastructure` | EF Core, Identity, JWT issuing, file storage, clock | Controllers, UI, product decisions outside infrastructure | [AppDbContext](../../../src/NetDocu.Infrastructure/Persistence/AppDbContext.cs#L12-L124), [IdentityService](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L15-L94) |
| `frontend` | React routes, auth context, server-state queries, signing UI | Server trust decisions | [App](../../../frontend/src/App.tsx#L15-L35), [api client](../../../frontend/src/api/client.ts#L19-L56) |
| `tests` | Architecture and API happy-path coverage | Product code | [LayerDependencyTests](../../../tests/NetDocu.ArchitectureTests/LayerDependencyTests.cs#L8-L36), [SigningHappyPathTests](../../../tests/NetDocu.Api.IntegrationTests/SigningHappyPathTests.cs#L10-L64) |

## Runtime Boundaries

```text
Browser React app
  -> fetch with Bearer token
ASP.NET Core controllers
  -> MediatR commands/queries
Application handlers
  -> Domain aggregate methods
  -> IAppDbContext abstraction
Infrastructure EF Core/Identity
  -> PostgreSQL
```

Public boundaries are HTTP routes, React routes, database migrations, and JWT claim shape. Private boundaries are domain methods, handler internals, EF mapping details, and frontend component state.

## Synthetic Repo Adjustment

Because this repo has no commit history, no issue tracker, and no real contribution conventions, treat the map as a clean scaffold, not proof of production maturity. The code is valuable for learning architecture shape; it should not be assumed secure or complete for real e-signature use.
