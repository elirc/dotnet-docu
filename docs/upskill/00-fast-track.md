# Fast Track

Goal: get one weekend win without pretending you understand the whole repo. You will run the app, trace one flow, make one small safe change, and explain one design tradeoff.

## Commands

| Command | Status | Notes |
| --- | --- | --- |
| `dotnet build NetDocu.sln` | Verified (original pass) | Build succeeded with 0 warnings and 0 errors. |
| `dotnet test NetDocu.sln --no-build` | Verified (original pass) | 3 architecture tests passed; the one Testcontainers happy path skipped because `RUN_TESTCONTAINERS` was not set. CI sets `RUN_TESTCONTAINERS: true` (`.github/workflows/ci.yml:38`), so it only runs there or when you set it and have Docker. |
| `npm run build` from `frontend/` | Verified | TypeScript and Vite production build succeeded. |
| `docker compose config --quiet` | Verified | Compose file is syntactically valid. |
| `dotnet tool run dotnet-ef database update --project .\src\NetDocu.Infrastructure --startup-project .\src\NetDocu.Api` | Inferred | Tool manifest exists, but this exact database update was not run in this documentation pass. |

## First 10 Files

1. [Program](../../src/NetDocu.Api/Program.cs#L14-L95): app composition, middleware order, auth, Swagger, health checks.
2. [AuthController](../../src/NetDocu.Api/Controllers/AuthController.cs#L8-L25): public auth endpoints.
3. [EnvelopesController](../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L9-L43): protected envelope API surface.
4. [CreateEnvelopeCommandHandler](../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L29-L51): application orchestration.
5. [Envelope](../../src/NetDocu.Domain/Envelopes/Envelope.cs#L5-L113): domain invariants and state transitions.
6. [Recipient.Sign](../../src/NetDocu.Domain/Envelopes/Recipient.cs#L43-L66): required-field completion rule.
7. [AppDbContext](../../src/NetDocu.Infrastructure/Persistence/AppDbContext.cs#L12-L124): persistence mapping and query filters.
8. [IdentityService](../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L15-L94): JWT and refresh token issuing.
9. [App](../../frontend/src/App.tsx#L15-L35): React route map and lazy loading.
10. [api client](../../frontend/src/api/client.ts#L19-L56): live API, token header, mock fallback, paged unwrapping.

## Trace These Two Flows

Start with "register to signed envelope" in [key flows](01-codebase-cartography/05-key-flows.md). Then trace "React signing view to API mutation" to connect frontend state, TanStack Query invalidation, and backend state transition.

## One Small Safe Change

Change the default list `pageSize` for documents from `20` to `25` in [DocumentsController.List](../../src/NetDocu.Api/Controllers/DocumentsController.cs#L14-L25) and [ListDocumentsQuery](../../src/NetDocu.Application/Documents/ListDocumentsQuery.cs#L7-L15). Run the build. Explain why this is a public-contract change even though it is tiny.

**Check:** both defaults must move together. The controller default (`DocumentsController.cs:18`) is what HTTP callers get; the record default (`ListDocumentsQuery.cs:9`) only matters for code that constructs the query without a page size. The frontend's `api.documents()` (`frontend/src/api/client.ts:49`) sends no `pageSize`, so the UI silently starts receiving 25 items. The handler still clamps to 1..100 (`ListDocumentsQuery.cs:22`). Revert the change afterwards.

## Teach-Back

In five minutes, explain why controllers stay thin here, why `Envelope.Send` belongs in the domain, and why `IdentityService.RefreshAsync` looking up plaintext refresh tokens (`IdentityService.cs:53`) is a security risk even if it works.

## What This Skips

This fast track skips real Docker-backed integration execution, database migration rollback practice, frontend browser E2E, and production-grade recipient signing authorization.
