# NetDocu

NetDocu is a DocuSign-style signing workflow application with a .NET 8 clean-architecture API, PostgreSQL persistence, JWT/refresh-token auth, and a React + TypeScript signing workspace.

## Stack

- .NET 8 Web API
- Clean architecture projects: `NetDocu.Api`, `NetDocu.Application`, `NetDocu.Domain`, `NetDocu.Infrastructure`
- EF Core with PostgreSQL
- React + TypeScript + Vite frontend
- TanStack Query for client data fetching
- JWT authentication
- FluentValidation
- Serilog
- OpenTelemetry
- Health checks
- Docker Compose local dependencies
- xUnit test projects under `tests/`

## Repository Layout

```text
src/
  NetDocu.Api/
  NetDocu.Application/
  NetDocu.Domain/
  NetDocu.Infrastructure/
tests/
  NetDocu.ArchitectureTests/
docker-compose.yml
NetDocu.sln
```

## Local Infrastructure

Start PostgreSQL:

```powershell
docker compose up -d postgres redis rabbitmq
```

Start PostgreSQL plus admin tooling:

```powershell
docker compose --profile tools up -d
```

Start observability services for local Serilog/OpenTelemetry wiring:

```powershell
docker compose --profile observability up -d
```

Default local service endpoints:

- PostgreSQL: `localhost:5432`
- Redis: `localhost:6379`
- RabbitMQ AMQP: `localhost:5672`
- RabbitMQ Management: `http://localhost:15672`
- pgAdmin: `http://localhost:8080`
- Jaeger UI: `http://localhost:16686`
- OTLP gRPC: `localhost:4317`
- OTLP HTTP: `localhost:4318`
- Seq: `http://localhost:5341`

Default development connection string:

```text
Host=localhost;Port=5432;Database=netdocu;Username=netdocu;Password=netdocu_dev_password
```

## Build And Test

Restore and build:

```powershell
dotnet restore .\NetDocu.sln
dotnet build .\NetDocu.sln
```

If `dotnet` is not on PATH on this machine, use the installed user-local SDK:

```powershell
& "$env:USERPROFILE\.dotnet\dotnet.exe" build .\NetDocu.sln
```

Restore local tools and apply EF Core migrations:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update --project .\src\NetDocu.Infrastructure --startup-project .\src\NetDocu.Api
```

Run tests:

```powershell
dotnet test .\tests\NetDocu.ArchitectureTests\NetDocu.ArchitectureTests.csproj
```

Run the API:

```powershell
dotnet run --project .\src\NetDocu.Api\NetDocu.Api.csproj
```

Seed a happy-path envelope after the API is running:

```powershell
.\scripts\seed-data.ps1 -BaseUrl https://localhost:7001
```

List endpoints use a consistent query contract:

```text
GET /api/v1/documents?page=1&pageSize=20&search=nda&sortBy=uploadedAt&sortDirection=desc
GET /api/v1/envelopes?page=1&pageSize=20&search=nda&status=sent&sortBy=updatedAt&sortDirection=desc
```

Responses are wrapped in `{ items, page, pageSize, totalCount, totalPages }`.

Run the frontend:

```powershell
cd frontend
npm install
npm run dev
```

The frontend uses mock data unless `VITE_API_URL` is set. To point it at the API, create `frontend/.env.local` with:

```text
VITE_API_URL=https://localhost:7001/api/v1
```

## CI

GitHub Actions workflow `.github/workflows/ci.yml` runs on pushes to `main` or `master` and on pull requests. It:

- Restores and builds `NetDocu.sln` with .NET 8.
- Starts a PostgreSQL 16 service for integration-test readiness.
- Discovers and runs test projects under `tests/`.
- Uploads `.trx` test results.
- Runs frontend install, lint, tests, and build only when `frontend/package.json` exists.

## Architecture Guardrails

The initial test scaffold enforces core project reference direction:

- `Domain` has no dependency on application, infrastructure, or API layers.
- `Application` can depend on `Domain`, but not infrastructure or API layers.
- `Infrastructure` can depend inward, but not on the API layer.
