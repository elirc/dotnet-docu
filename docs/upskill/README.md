# NetDocu Upskill Lab

This curriculum turns NetDocu into a training lab for a junior engineer growing toward mid-level and senior judgment. NetDocu is a freshly generated DocuSign-style app: a .NET 8 Web API, layered C# projects, EF Core/PostgreSQL persistence, Identity/JWT auth, and a React/Vite client. The repository has a single snapshot commit (`af6bb4d`), no issue history, and highly uniform style, so modules 06 and 07 treat contribution practice as a simulated OSS workflow. The strongest teaching areas are clean architecture boundaries, MediatR command/query handlers, domain invariants, EF Core mapping, frontend server-state handling, and test strategy. The biggest risk lesson is that synthetic repos can look orderly while hiding missing authorization depth, partial observability, unproven background infrastructure, and thin negative-path tests.

Snapshot pin: `af6bb4d` (Initial commit: netdocu snapshot). All anchors were re-checked against it on 2026-10-06; see [verification-log](08-reference/verification-log.md).

**What is filled and what is not:** 25 of the 47 files under `docs/upskill/` are one-line TODO stubs (listed at the end of the verification log). Two former stubs are now filled: [domain glossary](01-codebase-cartography/03-domain-glossary.md) and [data model and persistence](03-architecture-and-patterns/02-data-model-and-persistence.md). If a link from a module README lands on a stub, use the routes in the tables below; they only point at filled files.

**Test inventory (counted 2026-10-06):** 3 `[Fact]` tests in `tests/NetDocu.ArchitectureTests/LayerDependencyTests.cs` and 1 `[SkippableFact]` in `tests/NetDocu.Api.IntegrationTests/SigningHappyPathTests.cs`. There are no domain, handler or frontend tests.

## How To Use This Lab

| Track | Path | Outcome |
| --- | --- | --- |
| Weekend | [00-fast-track](00-fast-track.md), one key flow in [05-key-flows](01-codebase-cartography/05-key-flows.md), one comparison card in [07-comparative-implementations](03-architecture-and-patterns/07-comparative-implementations.md) | Run it, explain one feature, make one safe change. |
| Two weeks | Add [pattern catalog](03-architecture-and-patterns/05-pattern-catalog.md), [annotation drills](04-code-reading-gym/01-annotation-drills.md), and [debugging scenarios](05-quality-engineering/03-systematic-debugging.md) | Move from "where is it?" to "why is it shaped this way?" |
| Eight weeks | Add [good-first tickets](06-contribution-practice/01-good-first-tickets.md), [risk register](08-reference/risk-register.md), and [interview prep](07-career-and-collaboration/04-interview-prep-from-this-repo.md) | Practice cross-layer design, review, and tradeoff arguments. |
| Ongoing | Re-run drills after each feature; update risks and comparisons | Build senior instincts: consequences, rollback, blast radius. |

## Recommended Paths

| Learner | Start | Then |
| --- | --- | --- |
| Brand-new junior | [00-fast-track](00-fast-track.md) | Trace "register to signed envelope"; annotate [Envelope.Send](../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L80). |
| Junior familiar with .NET/React | [05-key-flows](01-codebase-cartography/05-key-flows.md) | Implement one ticket from [good-first tickets](06-contribution-practice/01-good-first-tickets.md). |
| Mid-level new to repo | [comparative implementations](03-architecture-and-patterns/07-comparative-implementations.md) | Defend or revise the current architecture with tests. |
| Senior doing architecture review | [risk register](08-reference/risk-register.md) | Prioritize three risks and write an RFC from [writing PRs and RFCs](07-career-and-collaboration/02-writing-prs-and-rfcs.md). |

## Conventions

Anchors use symbol plus line range, for example [Envelope.Send](../../src/NetDocu.Domain/Envelopes/Envelope.cs#L55-L80). Invented code is labeled `// Illustrative: not from this repo`. "Verified" commands were run in this session and logged. "Inferred" means the repo shape supports the statement, but the exact runtime behavior was not executed. Drills are meant to be done in a scratch branch or notebook unless a ticket explicitly asks for implementation.

Senior mindset line: a junior asks "how do I make it work?", a mid-level engineer asks "is this the right pattern?", and a senior asks "what does this commit us to, who pays, and how do we reduce risk?"
