# Security Checklist

Use this before merging anything that touches documents, envelopes, auth, or signing.

| Check | Evidence to inspect | Pass condition |
| --- | --- | --- |
| Authentication | [Program JWT config](../../../src/NetDocu.Api/Program.cs#L26-L41) | Issuer, audience, signing key, lifetime validation are set from secure config. Today all four validations are on, but the key comes from the committed `appsettings.json:8` (fallback `JwtOptions.cs:9`), so this check currently **fails**. |
| Resource authorization | [ListEnvelopes owner filter](../../../src/NetDocu.Application/Envelopes/ListEnvelopesQuery.cs#L23-L27) | Every read/write scopes by owner or recipient token. |
| IDOR | [CreateEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L33-L47) | Foreign ids are loaded with owner/tenant predicate before use. |
| Refresh tokens | [IdentityService](../../../src/NetDocu.Infrastructure/Auth/IdentityService.cs#L51-L92) | Tokens are hashed, rotated, revocable, and expire. |
| Validation | [CreateEnvelopeCommandValidator](../../../src/NetDocu.Application/Envelopes/CreateEnvelopeCommand.cs#L13-L27) | Request shape is validated and domain invariants remain in domain. |
| XSS/token theft | [sessionStore](../../../frontend/src/api/client.ts#L10-L17) | Token storage decision is deliberate; CSP and sanitization plan exists. |
| Rate limiting | [Program rate limiter](../../../src/NetDocu.Api/Program.cs#L56-L64) | Public endpoints have abuse protection. |
| Uploads | [LocalFileStorage](../../../src/NetDocu.Infrastructure/Services/LocalFileStorage.cs#L7-L19) | Content type, size, malware, and path rules are enforced before real uploads. Today there is no upload path: `IFileStorage` is registered (`Infrastructure/DependencyInjection.cs:42`) but no handler calls it, and `CreateDocumentCommandHandler` stores placeholder bytes (`CreateDocumentCommand.cs:27`). Re-check this row the day an upload endpoint appears. |

Pre-merge question: "Can a user influence an id in this request, and have we proved they own or are allowed to act on that resource?"
