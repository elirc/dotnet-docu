# Key Flows

## Flow: Register And Receive Tokens

**Why it matters:** Auth is the entrance to almost every protected feature. This flow teaches public endpoints, validation, Identity, JWT claims, and a security tradeoff.

**Open first:** [AuthController.Register](../../../src/NetDocu.Api/Controllers/AuthController.cs#L14-L16) sends the command through MediatR.

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | API | [AuthController](../../../src/NetDocu.Api/Controllers/AuthController.cs#L8-L25) | Accepts register/login/refresh without `[Authorize]`, but with rate limiting. | JSON command | Public endpoint abuse, brute force. |
| 2 | Application | [RegisterCommandValidator](../../../src/NetDocu.Application/Auth/RegisterCommand.cs#L9-L17) | Validates name, email, password length. | `RegisterCommand` | Validation is syntactic, not business policy. |
| 3 | Infrastructure | [IdentityService.RegisterAsync](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L19-L35) | Creates `AppUser` with normalized email. | Identity user | Duplicate and password errors become one `InvalidOperationException`. |
| 4 | Infrastructure | [IdentityService.IssueTokensAsync](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L64-L92) | Issues JWT and refresh token. | `AuthResponse` | Refresh token stored plaintext. |

**Validation & authorization:** Validation is in [RegisterCommandValidator](../../../src/NetDocu.Application/Auth/RegisterCommand.cs#L9-L17); rate limiting is attached at [AuthController](../../../src/NetDocu.Api/Controllers/AuthController.cs#L8-L10).  
**Persistence & side effects:** `UserManager.CreateAsync` and `UserManager.UpdateAsync` are side effects in [IdentityService](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L29-L35).  
**Tests:** None. The only auth exercise is the register call inside `SigningHappyPathTests.cs:17-22`.  
**Juniors miss:** Token issuing is not just a DTO return; it commits you to claim shape and refresh-token storage.  
**Seniors notice:** Plaintext refresh tokens create database disclosure risk.  
**Drill:** Write the expected `AuthResponse` fields and the claim names before reading the handler.  
**Check:** `AuthResponse(Token, RefreshToken, User)` (`AuthModels.cs:5`); claims are `sub`, `email` and a custom `name` (`IdentityService.cs:70-75`). A duplicate email surfaces as `InvalidOperationException` → **400** "Invalid request" (`ApiExceptionMiddleware.cs:29`), not 409.  
**Self-grade:** Basic: can find the files. Solid: can explain validation vs Identity errors. Strong: proposes hashed refresh-token storage and a migration plan.

## Flow: Create, Send, And Sign Envelope

**Why it matters:** This is the core product flow and the best place to learn layer ownership.

**Open first:** [Envelope.Send](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L80) is the domain rule gate.

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | API | [EnvelopesController.Create](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L26-L28) | Sends create request to MediatR. | `CreateEnvelopeCommand` | Controller does not check document ownership directly. |
| 2 | Application | [CreateEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L29-L51) | Creates aggregate, attaches document, creates recipient fields, writes audit event. | `Envelope` aggregate | It trusts `DocumentId`; ownership check is not proven here. |
| 3 | Domain | [Envelope.AttachDocument](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L28-L41) | Allows attachment only in draft. | `EnvelopeDocument` | No document existence invariant in domain. |
| 4 | Domain | [Envelope.Send](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L80) | Requires draft, at least one document, one recipient, fields for each recipient. | Status transition | Invariants are strong for shape, weak for recipient authorization. |
| 5 | Application | [SignEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/SignEnvelopeCommand.cs#L23-L45) | Loads the envelope by id **and** `OwnerId == currentUser.UserId`, picks the lowest-`RoutingOrder` unsigned recipient, maps missing values to `Label ?? "Signed"`. | field ids and values | Owner-gated signing, not recipient-token scoped: the sender signs on behalf of whoever is next. |
| 6 | Domain | [Recipient.Sign](../../../src/NetDocu.Domain/Envelopes/Recipient.cs#L43-L66) | Completes fields and marks recipient signed. | field values | Partial values fail after mutating fields in memory before SaveChanges. |

**Validation & authorization:** `[Authorize]` protects envelope endpoints at [EnvelopesController](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L9-L12). Owner filters appear in queries and commands, for example [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L23-L27).  
**Persistence & side effects:** EF writes aggregate plus audit event in [CreateEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L45-L47).  
**Tests:** Happy path exists in [SigningHappyPathTests](../../../tests/NetDocu.Api.IntegrationTests/SigningHappyPathTests.cs#L10-L65), skipped locally unless Testcontainers are enabled.  
**Juniors miss:** The controller does not contain business logic because business rules live in the aggregate.  
**Seniors notice:** A real signing system needs recipient-scoped access, idempotency, email delivery, and tamper evidence.  
**Drill:** Fill a trace table with envelope status after each step.  
**Check:** use `SigningHappyPathTests` (one recipient) as the script. Expected: create → `draft` (`Envelope.cs:22`), send → `sent` (`Envelope.cs:77`), sign → `completed` because the only recipient is now `Signed` (`Envelope.cs:94-98`). Then redo it for two recipients: after the first sign call the envelope stays `sent`, because `CompleteRecipient` only flips to `Completed` when *all* recipients are signed, and `Recipient.Sign` ignores submitted field ids that belong to the other recipient (it only iterates its own `_fields`, `Recipient.cs:50-56`).  
**Self-grade:** Basic: statuses are named. Solid: invariants are identified. Strong: spots missing document ownership and recipient-token risks.

## Flow: List Envelopes With Pagination

**Why it matters:** List endpoints are public contracts and performance boundaries.

**Open first:** [ListEnvelopesQuery](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L9-L15) defines the query contract.

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | API | [EnvelopesController.List](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L15-L24) | Binds query parameters. | page, pageSize, search, status, sort | Defaults become client-facing behavior. |
| 2 | Application | [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L19-L27) | Starts owner-scoped EF query with eager loading. | `IQueryable<Envelope>` | Includes before count may affect generated SQL complexity. |
| 3 | Application | [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L29-L48) | Applies search, status, and sort. | filtered query | `ToLower().Contains` can miss indexes. |
| 4 | Application | [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L50-L57) | Counts, pages, projects. | `PagedResult<EnvelopeSummary>` | Count and page are two DB operations. |

**Validation & authorization:** Owner scope is in [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L23-L27).  
**Persistence & side effects:** Read-only EF query with `AsNoTracking`.  
**Tests:** No direct pagination test found.  
**Juniors miss:** `IQueryable` is a query recipe until materialization.  
**Seniors notice:** Search shape determines index strategy.  
**Drill:** Predict generated SQL shape for `status=sent&sortBy=updatedAt`.  
**Self-grade:** Basic: can name parameters. Solid: can explain owner filter. Strong: proposes an index and verifies plan.

## Flow: React Signing View To API Mutation

**Why it matters:** This connects UI state, client-side completion, API mutation, and cache invalidation.

**Open first:** [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L9-L130).

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | React route | [App](../../../frontend/src/App.tsx#L23-L29) | Protected route loads signing page. | `:id` route param | Auth is token presence, not role-based. |
| 2 | React Query | [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L13-L19) | Fetches envelope and copies fields into local state. | `SignatureField[]` | Local copy can become stale. |
| 3 | UI state | [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L73-L88) | Clicking a field writes a signed value. | partial field update | Client decides values; server must validate. |
| 4 | Mutation | [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L24-L31) | Calls sign API and invalidates caches. | envelope detail | Error path only shows message. |
| 5 | API client | [api.signEnvelope](../../../frontend/src/api/client.ts#L53-L55) | Posts fields to `/envelopes/{id}/sign`. | JSON body | Works with or without `/api/v1` in `VITE_API_URL`: every controller declares both `api/v1/...` and an unversioned alias route (`EnvelopesController.cs:11-12`). Two live route shapes is itself a contract to retire later. |

**Validation & authorization:** Frontend protected route is [ProtectedRoute](../../../frontend/src/components/ProtectedRoute.tsx#L1-L11); server authorization is [EnvelopesController](../../../src/NetDocu.Api/Controllers/EnvelopesController.cs#L9-L12).  
**Persistence & side effects:** Final mutation reaches [Envelope.CompleteRecipient](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L82-L101).  
**Tests:** Frontend build was verified; no browser E2E test found.  
**Juniors miss:** Client validation is experience, not security.  
**Seniors notice:** Recipient identity should be proved server-side, not inferred from first unsigned recipient.  
**Drill:** Disable one field click and predict backend failure.  
**Self-grade:** Basic: can follow route to mutation. Solid: can explain cache invalidation. Strong: designs recipient-token signing.

## Flow: Exception To Problem Details

**Why it matters:** Error shape is part of the API contract and debugging surface.

**Open first:** [ApiExceptionMiddleware.WriteProblemAsync](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L21-L55).

| Step | Owner | File | What happens | Data shape | Risk |
| --- | --- | --- | --- | --- | --- |
| 1 | Pipeline | [Program](../../../src/NetDocu.Api/Program.cs#L73-L88) | Correlation and exception middleware wrap downstream endpoints. | HTTP request | Middleware order decides what gets caught. |
| 2 | Exception map | [ApiExceptionMiddleware](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L23-L31) | Maps known exceptions to HTTP statuses. | status/title/detail | Validation errors are flattened into a string. |
| 3 | Response | [ApiExceptionMiddleware](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L42-L54) | Writes `application/problem+json` with correlation id. | RFC 7807-ish object | Model binding defaults may differ. |

**Validation & authorization:** FluentValidation failures are handled at [ApiExceptionMiddleware](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L23-L26).  
**Persistence & side effects:** None, but errors may occur after in-memory aggregate mutation before `SaveChanges`.  
**Tests:** No direct error-shape test found.  
**Juniors miss:** A problem detail payload is a client contract, not just logging.  
**Seniors notice:** Validation extensions should preserve field-level errors.  
**Drill:** Sketch the JSON body for an empty `Subject`.  
**Check:** status 400, title `Validation failed`, `detail` is the FluentValidation messages joined with `"; "` (`ApiExceptionMiddleware.cs:25`), `instance` is the request path, and `correlationId` equals the `X-Correlation-Id` response header because `CorrelationIdMiddleware` overwrites `TraceIdentifier` first (`CorrelationIdMiddleware.cs:12`, `Program.cs:75-76`). There is no `errors` dictionary.  
**Self-grade:** Basic: status code predicted. Solid: correlation id explained. Strong: proposes a test for validation extension shape.
