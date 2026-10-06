# Annotation Drills

Use this template: inputs, outputs, dependencies, invariants, side effects, failure modes, tests that should exist.

## Drill 1: Envelope.Send

Annotate [Envelope.Send](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L80).  
Focus: invariant, state transition, idempotency.  
Self-grade: Basic names `Draft -> Sent`; Solid lists all four preconditions (draft status, a document, a recipient, a field per recipient: `Envelope.cs:57-75`); Strong explains why `Send` is not idempotent and how API retries might behave.

## Drill 2: Recipient.Sign

Annotate [Recipient.Sign](../../../src/NetDocu.Domain/Envelopes/Recipient.cs#L43-L66).  
Focus: required field completion and in-memory mutation before persistence.  
Self-grade: Basic finds required field check; Solid notices declined/signed state guard (and that nothing ever sets `Declined`: grep finds no caller that assigns it); Strong proposes a regression test for missing required values.

## Drill 3: ListEnvelopesQueryHandler

Annotate [ListEnvelopesQueryHandler.Handle](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L19-L58).  
Focus: `IQueryable`, owner filter, eager loading, count/page split.  
Self-grade: Basic explains page/pageSize; Solid explains why `AsNoTracking` fits; Strong identifies index risk from `ToLower().Contains`.

## Drill 4: IdentityService.RefreshAsync

Annotate [IdentityService.RefreshAsync](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L51-L62).  
Focus: token lookup, expiry, rotation.  
Self-grade: Basic explains lookup; Solid identifies plaintext storage; Strong sketches hashing plus replay detection.

## Drill 5: SigningPage Mutation

Annotate [SigningPage sign mutation](../../../frontend/src/features/signing/SigningPage.tsx#L24-L31).  
Focus: server state invalidation, navigation, error path.  
Self-grade: Basic names invalidated queries; Solid explains stale local field state; Strong proposes a browser E2E assertion.

## Drill 6: Exception Middleware

Annotate [ApiExceptionMiddleware.WriteProblemAsync](../../../src/NetDocu.Api/Services/ApiExceptionMiddleware.cs#L21-L55).  
Focus: error contract, logging severity, correlation id.  
Self-grade: Basic maps exception to status; Solid spots flattened validation errors; Strong writes a contract test plan.
