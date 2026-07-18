# Testing Strategy

| Layer | What belongs here | Existing evidence | Gaps |
| --- | --- | --- | --- |
| Domain unit tests | Invariants and transitions such as send/sign/void. | Domain code exists in [Envelope](../../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L113). | No domain unit test project found. |
| Application tests | Validation, owner scoping, handler decisions. | Handlers exist, for example [ListEnvelopesQueryHandler](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L19-L58). | No focused handler tests found. |
| API integration tests | Auth, routing, serialization, EF migrations. | [SigningHappyPathTests](../../../tests/NetDocu.Api.IntegrationTests/SigningHappyPathTests.cs#L10-L64). | Negative authz and validation tests missing. |
| Architecture tests | Project dependency direction. | [LayerDependencyTests](../../../tests/NetDocu.ArchitectureTests/LayerDependencyTests.cs#L8-L36). | Semantic boundary leaks not covered. |
| Frontend component/E2E | Route guards, forms, signing interaction. | Build proves TypeScript; [SigningPage](../../../frontend/src/features/signing/SigningPage.tsx#L9-L130) is untested. | No browser E2E or component tests found. |

Do not test EF Core by mocking `DbSet` for complex queries. Prefer Testcontainers or a real provider because query translation is the thing you need confidence in.
