# Learning Rubrics

## Junior

| Behavior | Observable evidence |
| --- | --- |
| Runs project safely | Uses README commands and records failures. |
| Traces one feature | Can walk controller -> handler -> domain -> EF -> UI for one flow. |
| Makes small changes | Touches one layer at a time and runs targeted checks. |
| Asks useful questions | Includes what was tried and exact error output. |

## Mid-Level

| Behavior | Observable evidence |
| --- | --- |
| Designs cross-layer changes | Names API, application, domain, persistence, frontend impact. |
| Writes useful tests | Tests risk, not just coverage. |
| Reviews for maintainability | Spots duplicated query logic, missing negative paths, weak contracts. |
| Debugs systematically | Reproduces, narrows, measures, adds regression coverage. |

## Senior

| Behavior | Observable evidence |
| --- | --- |
| Reasons in tradeoffs | Can defend direct DbContext vs repository with costs and switch signal. |
| Reduces risk | Prioritizes authorization, token storage, observability, rollback. |
| Protects future maintainers | Turns conventions into tests, docs, and migration plans. |
| Communicates clearly | Writes RFCs that compare options and name who pays for each choice. |
