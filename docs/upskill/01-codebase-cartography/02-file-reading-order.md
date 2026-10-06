# File Reading Order

## Junior Path

| Order | File | Look for |
| --- | --- | --- |
| 1 | [README](../../../README.md#L1-L18) | What the app claims to be. |
| 2 | [Program](../../../src/NetDocu.Api/Program.cs#L14-L95) | Middleware order and service registration. |
| 3 | [AuthController](../../../src/NetDocu.Api/Controllers/AuthController.cs#L8-L25) | Route shape. |
| 4 | [EnvelopesController](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L9-L43) | Protected endpoints. |
| 5 | [CreateEnvelopeCommand](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L9-L51) | Request, validation, handler. |
| 6 | [Envelope](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L5-L113) | Domain state machine. |
| 7 | [App](../../../frontend/src/App.tsx#L15-L35) | Client routes. |
| 8 | [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L9-L130) | UI flow. |

## Mid-Level Path

| Order | File | Look for |
| --- | --- | --- |
| 1 | [IAppDbContext](../../../src/NetDocu.Application/Abstractions/IAppDbContext.cs#L8-L14) | Persistence abstraction. |
| 2 | [AppDbContext](../../../src/NetDocu.Infrastructure/Persistence/AppDbContext.cs#L12-L124) | Mapping, query filters, concurrency token (configured but never incremented: see [risk register](../08-reference/risk-register.md)). |
| 3 | [ListEnvelopesQuery](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L9-L58) | Query composition and paging. |
| 4 | [ApiExceptionMiddleware](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L21-L55) | Error contract. |
| 5 | [IdentityService](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L15-L94) | Auth lifecycle. |
| 6 | [SigningHappyPathTests](../../../tests/NetDocu.Api.IntegrationTests/SigningHappyPathTests.cs#L10-L65) | End-to-end API proof. |

## Senior Path

| Order | File | Look for |
| --- | --- | --- |
| 1 | [LayerDependencyTests](../../../tests/NetDocu.ArchitectureTests/LayerDependencyTests.cs#L8-L36) | What architecture is enforced. |
| 2 | [docker-compose](../../../docker-compose.yml#L3-L88) | Services claimed versus services used. |
| 3 | [CI](../../../.github/workflows/ci.yml#L13-L108) | What feedback gates exist. |
| 4 | [risk register](../08-reference/risk-register.md) | Where synthetic cleanliness hides gaps. |
