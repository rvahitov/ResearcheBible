# Tech Context

## Platform
- .NET 10 (`TargetFramework=net10.0`)
- C# with nullable enabled and analyzers enforced

## Solution Structure
- `src/ResearchBible.Library` (domain + application)
- `src/ResearchBible.Library.EntityFramework` (EF infrastructure)
- `src/ResearchBible.Library.EntityFramework.Postgres` (Npgsql + migrations)
- `src/ResearchBible.Library.Service` (Web API via FastEndpoints)
- `src/ResearchBible.ServiceDefaults` (Aspire-like defaults for telemetry/discovery/resilience)
- `src/ResearchBible.Aspire` (distributed app host)
- `tests/ResearchBibe.Library.Tests` (domain/app tests)
- `tests/ResearchBible.Library.EntityFramework.Tests` (EF entity mapping tests)

## Key Libraries
- MediatR
- FastEndpoints + FastEndpoints.Swagger
- EF Core Relational + Npgsql provider
- FluentMigrator + Postgres runner
- OpenTelemetry packages
- xUnit + FakeItEasy + coverlet

## Configuration
- Central package versioning via `Directory.Packages.props`.
- Shared build quality settings via `Directory.Build.props`.
- DB connection expected as `ConnectionStrings:LibraryDb`.
- MediatR license key from `MEDIATR_LICENSE` environment variable.

## Local Runtime (Observed)
- `compose.yaml` defines `postgres` and `adminer`.
- Aspire app host provisions PostgreSQL and references `ResearchBible.Library.Service`.

## Known Technical Notes
- `tests/ResearchBibe.Library.Tests` folder name contains a typo (`ResearchBibe` vs `ResearchBible`).
- Service startup runs migrations using `IStartable` implementations from DI.

## Useful Commands (to adapt per environment)
```bash
# restore/build/test
dotnet restore
dotnet build
dotnet test

# run API service
dotnet run --project src/ResearchBible.Library.Service/ResearchBible.Library.Service.csproj

# run Aspire host
dotnet run --project src/ResearchBible.Aspire/ResearchBible.Aspire.csproj
```
