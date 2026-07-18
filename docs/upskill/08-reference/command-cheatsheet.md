# Command Cheatsheet

| Command | Status | Log reference |
| --- | --- | --- |
| `git rev-parse HEAD` | Verified failed | No commit exists; see verification log. |
| `git log --oneline -30` | Verified failed | Unborn branch; see provenance. |
| `rg --files` | Verified | Inventory command used. |
| `& "$env:USERPROFILE\.dotnet\dotnet.exe" build NetDocu.sln --no-restore` | Verified passed | Build output in verification log. |
| `& "$env:USERPROFILE\.dotnet\dotnet.exe" test NetDocu.sln --no-build` | Verified passed with one skip | Test output in verification log. |
| `npm run build` in `frontend/` | Verified passed | Frontend output in verification log. |
| `docker compose config --quiet` | Verified passed | Empty success output. |
| `dotnet tool run dotnet-ef database update --project .\src\NetDocu.Infrastructure --startup-project .\src\NetDocu.Api` | Inferred | Not run in this documentation pass. |
