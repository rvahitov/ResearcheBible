# System Patterns

## Architecture Style
Modular monolith with layered boundaries:
- Domain + application handlers in `ResearchBible.Library`
- Infrastructure/persistence adapters in `ResearchBible.Library.EntityFramework*`
- Transport layer (FastEndpoints HTTP API) in `ResearchBible.Library.Service`
- Runtime orchestration in `ResearchBible.Aspire`

## Dependency Direction
- `ResearchBible.Library` is core.
- `ResearchBible.Library.EntityFramework` depends on core.
- `ResearchBible.Library.EntityFramework.Postgres` depends on EF layer.
- `ResearchBible.Library.Service` depends on Postgres + service defaults.
- `ResearchBible.Aspire` composes service + PostgreSQL container.

## Key Patterns
- **Mediator pattern**: Command/query flow via MediatR.
- **Repository abstraction**: Domain ports (`IAggregateRootRepository`, `IBookRepository`, `ITextUnitRepository`) backed by EF adapters.
- **Unit of Work**: Handler-level transaction semantics around repository save/commit.
- **DTO mapping at edge**: Endpoint layer maps request/response DTOs to domain commands/queries.
- **Startup tasks**: `IStartable` abstraction used to run migrations on startup.

## Data Pattern
- EF Core `LibraryDataContext` uses value converters for strongly typed IDs (`BookId`, `TextUnitId`).
- FluentMigrator runner scans migration assemblies and executes `MigrateUp()`.

## Runtime Flow (Typical Write)
1. HTTP request enters FastEndpoints endpoint.
2. Endpoint builds domain command.
3. MediatR dispatches to application handler.
4. Handler uses repository + unit of work.
5. EF layer persists state.
6. Endpoint returns status code + route link when needed.

## Runtime Flow (Typical Read)
1. HTTP request enters endpoint.
2. Endpoint builds query object.
3. MediatR query handler retrieves read model/domain data.
4. Endpoint maps to DTO and returns JSON.

## Cross-Cutting Patterns
- OpenTelemetry configured in `ResearchBible.ServiceDefaults`.
- Health checks available in development through default endpoints.
- Endpoint post-processors map domain exceptions to HTTP responses.
