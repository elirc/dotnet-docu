# Domain Glossary

Every term below is defined by code in `src/NetDocu.Domain/`. If a word in the UI or docs is not here, check whether the server actually has it before using it in a design.

| Term | Defined in | Meaning in this repo |
| --- | --- | --- |
| Document | `Documents/Document.cs:5-25` | Metadata for a file owned by one user: `OwnerId`, `FileName`, `ContentType`, `SizeBytes`, `StorageKey`, `Checksum`. No bytes are stored today; `CreateDocumentCommandHandler` hashes a placeholder string (`Application/Documents/CreateDocumentCommand.cs:27-35`). |
| Envelope | `Envelopes/Envelope.cs:5-113` | The aggregate root: a subject, an optional message, attached documents and recipients. All state changes go through its methods. |
| EnvelopeDocument | `Envelopes/EnvelopeDocument.cs` | Join row (`EnvelopeId`, `DocumentId`, `Order`). Composite key in `AppDbContext.cs:68-72`. It holds only an id, so nothing proves the document exists or belongs to the sender. |
| Recipient | `Envelopes/Recipient.cs:5-67` | A signer on one envelope: `Name`, lowercased `Email`, `RoutingOrder`, status, and its own signature fields. Not a user account. |
| RoutingOrder | `Recipient.cs:20` | Integer order. `SignEnvelopeCommandHandler` signs the lowest-order unsigned recipient (`SignEnvelopeCommand.cs:36`). Validation requires `> 0` (`CreateEnvelopeCommand.cs:24`). |
| SignatureField | `Envelopes/SignatureField.cs` | A box on a page (`PageNumber`, `X`, `Y`, `Width`, `Height`, decimals) with `Required` and a `Value`. `IsComplete` is true when it is optional or has a non-blank value. |
| SignatureFieldType | `Envelopes/SignatureFieldType.cs` | `Signature`, `Initials`, `Text`, `DateSigned`. Envelope creation only ever adds `Signature` and `DateSigned` (`CreateEnvelopeCommand.cs:41-42`); the API labels `DateSigned` as `"Date"` (`EnvelopeProjector.cs:45`). |
| EnvelopeStatus | `Envelopes/EnvelopeStatus.cs` | `Draft` → `Sent` (`Send`) → `Completed` (when every recipient is signed). `Voided` exists via `Void()`, but no handler calls it. |
| RecipientStatus | `Envelopes/RecipientStatus.cs` | `Pending`, `Viewed`, `Signed`, `Declined`. Only `Signed` is reachable through the API: `MarkViewed` has no caller and nothing sets `Declined`. |
| AuditableEntity | `Common/AuditableEntity.cs` | Base class: `Id`, `CreatedAt`, `UpdatedAt`, `DeletedAt`, `Version`, computed `IsDeleted`. |
| AuditEvent | `Audit/AuditEvent.cs` | Row written by handlers with an action string (`envelope.created`, `envelope.sent`, `envelope.signed`, `document.created`) and the request's correlation id. |
| DomainException | `Common/DomainException.cs` | Thrown when an invariant fails. Mapped to HTTP 409 by `ApiExceptionMiddleware.cs:28`. |

**Exercise.** Goal: say which statuses a client can actually observe through the API today. **Check:** envelopes: `draft`, `sent`, `completed` (never `voided`, because nothing calls `Void`). Recipients: `pending`, `signed`. Confirm by searching `src` for `.Void(` and `MarkViewed(`: neither has a caller.
