# Architecture Critique

## Strong Choices

| Choice | Evidence | Why it helps |
| --- | --- | --- |
| Layer references are explicit and tested (though the build's cycle check already forbids the same edges). | [LayerDependencyTests](../../../tests/NetDocu.ArchitectureTests/LayerDependencyTests.cs#L8-L36). | Prevents obvious dependency direction regressions. |
| Domain owns envelope state transitions. | [Envelope.Send](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L80). | Business rules are not hidden in controllers. |
| EF mapping supports private collections. | [AppDbContext.ConfigureEnvelope](../../../src/NetDocu.Infrastructure/Persistence/AppDbContext.cs#L44-L72). | Preserves aggregate mutation boundaries. |
| Frontend uses route-level lazy loading. | [App](../../../frontend/src/App.tsx#L8-L13). | Keeps large screens split into separate chunks. |

## Confirmed Risks

| Priority | Risk | Evidence | Recommendation |
| --- | --- | --- | --- |
| 1 | Recipient authorization is not product-grade. | [SignEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/SignEnvelopeCommand.cs#L23-L45). | Add recipient signing tokens and audit identity. |
| 2 | Document ownership is not proven during envelope creation. | [CreateEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L33-L47). | Load document by `OwnerId` before attach. |
| 3 | Refresh tokens are plaintext. | [IdentityService.IssueTokensAsync](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L85-L92). | Hash, rotate, revoke. |
| 4 | Observability is partial. | [Program](../../../src/NetDocu.Api/Program.cs#L65-L69). | Add OTLP exporter and trace attributes for envelope ids. |
| 5 | The persistence safety nets are configured but inert. | `Version` concurrency token never increments ([AuditableEntity](../../../src/NetDocu.Domain/Common/AuditableEntity.cs#L9)); soft delete has filters but no caller of `SoftDelete`. | Make `Version` real (or map `xmin`) and write the two-context conflict test before adding features. |

## If I Owned This For 3 Months

1. Security baseline: recipient-token signing, document ownership checks, hashed refresh tokens.
2. Quality baseline: unit tests for `Envelope`, validation problem-details tests, integration tests for IDOR.
3. Operations baseline: OTLP exporter, structured audit-event review, health checks that include database.
4. Product baseline: actual file upload/download and signing evidence.

Migration strategy: make one security improvement at a time, write characterization tests first, keep rollback simple, and avoid broad rewrites until risks are tested.
