# Good First Tickets

This is a simulated OSS workflow because provenance indicates this repo is freshly generated.

## Ticket 1: Add Field-Level Validation Problem Details

**Difficulty:** Easy **Time:** 2 hours **Skills:** ASP.NET Core, FluentValidation  
**Story:** As an API client, I want validation errors by field so that forms can display precise messages.  
**Acceptance criteria:** Response includes `errors` extension; existing status mapping remains.  
**Read first:** [ApiExceptionMiddleware](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L21-L55).  
**Files likely touched:** `src/NetDocu.Api/Services/ApiExceptionMiddleware.cs`, API tests.  
**Implementation plan:** Preserve `ProblemDetails`; add extension dictionary from `ValidationException.Errors`; add test.  
**What could go wrong:** Breaking current frontend error assumptions.

## Ticket 2: Add Unit Tests For Envelope.Send

**Difficulty:** Easy **Time:** 2 hours **Skills:** xUnit, domain testing  
**Story:** As a maintainer, I want domain transition tests so regressions fail fast.  
**Acceptance criteria:** Tests cover no documents, no recipients, no fields, success.  
**Read first:** [Envelope.Send](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L80).  
**Files likely touched:** new domain test project.  
**Implementation plan:** Create test project; construct aggregate; assert `DomainException`.  
**What could go wrong:** Over-testing private implementation instead of public behavior.

## Ticket 3: Hash Refresh Tokens

**Difficulty:** Medium **Time:** 4 hours **Skills:** security, Identity  
**Story:** As a user, I want refresh tokens protected if the database leaks.  
**Acceptance criteria:** Store hash, compare hash, rotate token; old plaintext migration handled.  
**Read first:** [IdentityService.RefreshAsync](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L51-L62).  
**Files likely touched:** `IdentityService`, `AppUser`, migration.  
**Implementation plan:** Add hash helper; store token hash; update refresh lookup; add tests.  
**What could go wrong:** You cannot query by salted hash unless design includes lookup id or deterministic hash.

## Ticket 4: Add Document Ownership Check On Envelope Create

**Difficulty:** Medium **Time:** 3 hours **Skills:** authorization, EF  
**Story:** As a tenant user, I cannot attach someone else's document to my envelope.  
**Acceptance criteria:** `CreateEnvelopeCommandHandler` checks document owner before attach.  
**Read first:** [CreateEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L33-L47).  
**Files likely touched:** handler and integration test.  
**What could go wrong:** Returning 404 vs 403 can reveal resource existence.

## Ticket 5: Add Envelope Pagination Tests

**Difficulty:** Easy **Time:** 2 hours **Skills:** integration tests  
**Story:** As an API client, I need stable pagination behavior.  
**Acceptance criteria:** page size clamp, status filter, sort direction tested.  
**Read first:** [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L19-L58).  
**What could go wrong:** Tests become order-dependent without deterministic seed data.

## Ticket 6: Add Frontend Refresh Token Handling

**Difficulty:** Medium **Time:** 4 hours **Skills:** React, auth  
**Story:** As a user, I stay signed in without manually logging in after access-token expiry.  
**Acceptance criteria:** Auth response stores refresh token; failed 401 can refresh once.  
**Read first:** [sessionStore](../../../frontend/src/api/client.ts#L10-L17) and [AuthProvider](../../../frontend/src/features/auth/AuthContext.tsx#L13-L35).  
**What could go wrong:** Infinite refresh loops; storing refresh token in localStorage increases XSS impact.

## Ticket 7: Configure OTLP Exporter

**Difficulty:** Easy **Time:** 2 hours **Skills:** OpenTelemetry  
**Story:** As an operator, I want traces visible in local Jaeger.  
**Acceptance criteria:** Local traces export to compose Jaeger when configured.  
**Read first:** [OpenTelemetry registration](../../../src/NetDocu.Api/Program.cs#L65-L69) and [docker-compose jaeger](../../../docker-compose.yml#L62-L72).  
**What could go wrong:** Hard-coding exporter endpoint breaks production config.

## Ticket 8: Replace Mock Drift With Contract Fixture

**Difficulty:** Medium **Time:** 3 hours **Skills:** TypeScript, API contracts  
**Story:** As a frontend maintainer, I want mock responses to match real DTOs.  
**Acceptance criteria:** Mock auth includes refreshToken; paged lists match server shape or explicit unwrap tests exist.  
**Read first:** [mockRequest](../../../frontend/src/api/client.ts#L109-L179).  
**What could go wrong:** Overengineering generated clients before API stabilizes.
