# Data Model And Persistence

All mapping lives in one file, [AppDbContext](../../../src/NetDocu.Infrastructure/Persistence/AppDbContext.cs#L12-L124). There is one migration, `Persistence/Migrations/20260610182312_InitialCreate.cs`.

## What The Mapping Does

| Concern | Where | What it means |
| --- | --- | --- |
| Identity tables + app tables in one context | `AppDbContext.cs:12-13` | `IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>`, so users and envelopes share one database and one `SaveChanges`. |
| Schema | `AppDbContext.cs:23` | Everything goes in the `netdocu` schema. |
| Enums as strings | `AppDbContext.cs:51,83,97` | `Status` and `Type` are stored as text (max 32), so renaming an enum member is a data migration. |
| Private collections | `AppDbContext.cs:54-55,84` | `UsePropertyAccessMode(Field)` lets EF fill `_recipients`, `_documents` and `_fields` while the public API stays `IReadOnlyCollection`. |
| Shadow foreign key | `AppDbContext.cs:80` | `Recipient` has no `EnvelopeId` property in C#; EF keeps it as a shadow property. |
| Cascades | `AppDbContext.cs:57-65,85-88` | Deleting an envelope row cascades to recipients, envelope-documents and fields. |
| Soft-delete filter | `AppDbContext.cs:40,52` | Global `HasQueryFilter(x => x.DeletedAt == null)` on `Document` and `Envelope` only, not on recipients or fields. |
| Concurrency token | `AppDbContext.cs:118-123` | `Version` on every auditable entity is marked `IsConcurrencyToken()`. |

## Three Things That Look Safer Than They Are

1. **The concurrency token never changes.** `Version` has a private setter and no code increments it (`AuditableEntity.cs:9`). EF adds `WHERE "Version" = 0` to updates, which always matches, so concurrent writes are last-write-wins.
2. **Soft delete is filtered twice and used never.** The global filter already hides deleted rows, yet six handlers also add `!x.IsDeleted`. `IsDeleted` is a computed, get-only property (`AuditableEntity.cs:11`) and does not appear in `AppDbContextModelSnapshot.cs`, so EF Core probably cannot translate it (runtime unverified). Nothing calls `SoftDelete`.
3. **Document ownership is not a relationship.** `EnvelopeDocument` stores a `DocumentId` with no foreign key to `Document` configured in `AppDbContext.cs:68-72`, so the database will accept any Guid.

## Exercise

Goal: predict what the database stores for one envelope created by `SigningHappyPathTests` (one recipient), before reading the migration. Assume the queries translate; if point 2 bites, the test stops at the send step.

**Check:** 1 `Envelopes` row (`Status = 'Draft'`, then `'Sent'`, then `'Completed'`), 1 `EnvelopeDocuments` row with `Order = 1` (`Envelope.cs:40`), 1 `Recipient` row with a lowercased email (`Recipient.cs:14`), 2 `SignatureField` rows (Signature at 62/68 and DateSigned at 62/78, both required: `CreateEnvelopeCommand.cs:41-42`), and 4 `AuditEvents` rows across the test (`document.created`, `envelope.created`, `envelope.sent`, `envelope.signed`). Every `Version` column stays 0. Then open `20260610182312_InitialCreate.cs` and confirm two details: `Recipient` and `SignatureField` tables are singular (they have no `DbSet`, so EF names them after the type), and `EnvelopeDocuments` has a foreign key only to `Envelopes` (`InitialCreate.cs:257-261`), none to `Documents`.
