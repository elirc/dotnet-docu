# Command Cheatsheet

| Command | Status | Log reference |
| --- | --- | --- |
| `git log --oneline` | Verified 2026-10-06 | One commit: `af6bb4d Initial commit: netdocu snapshot`. The original pass ran before that commit existed; see verification log. |
| `rg --files` | Verified | Inventory command used. |
| `dotnet build NetDocu.sln` | Verified passed (original pass) | Build output in verification log. |
| `dotnet test NetDocu.sln --no-build` | Verified passed with one skip (original pass) | 3 architecture tests pass; the integration test skips unless `RUN_TESTCONTAINERS=true`. |
| `dotnet test tests/NetDocu.ArchitectureTests --filter LayerDependencyTests` | Inferred | Runs only the 3 layer-direction tests; no Docker needed. |
| `npm run build` in `frontend/` | Verified passed (original pass) | Frontend output in verification log. |
| `docker compose config --quiet` | Verified passed (original pass) | Empty success output. |
| `dotnet tool run dotnet-ef database update --project .\src\NetDocu.Infrastructure --startup-project .\src\NetDocu.Api` | Inferred | Not run. The tool manifest is `.config/dotnet-tools.json`; the only migration is `20260610182312_InitialCreate`. |
