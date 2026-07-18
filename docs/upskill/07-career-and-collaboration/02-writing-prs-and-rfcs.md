# Writing PRs And RFCs

## PR Template

```md
## What
[One paragraph.]

## Why
[User value or risk reduced.]

## How Tested
- [ ] dotnet build
- [ ] dotnet test
- [ ] frontend build if touched
- [ ] manual/API scenario if needed

## Risk And Rollback
[Blast radius, migration, config, rollback.]

## Follow-ups
[Known non-blocking work.]
```

## RFC Template

Use this for changes such as recipient signing tokens, refresh-token hashing, or search redesign.

| Section | Prompt |
| --- | --- |
| Problem | What fails today? Anchor it, for example [SignEnvelopeCommandHandler](../../../src/NetDocu.Application/Envelopes/SignEnvelopeCommand.cs#L25-L47). |
| Constraints | Security, compatibility, migration, tests, rollout. |
| Options | At least two viable designs and what each commits the team to. |
| Recommendation | Why this option now. |
| Migration | Data changes, deploy order, rollback. |
| Verification | Unit, integration, E2E, operational checks. |

Good commit message style: `Add recipient-scoped signing token validation`, not `fix stuff`.
