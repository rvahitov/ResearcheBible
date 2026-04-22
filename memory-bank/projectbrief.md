# Project Brief

## Project
ResearchBible

## Summary
ResearchBible is a .NET 10 solution for managing books and text units (chapter/verse-like content) with a modular architecture:
- Domain/application logic in `src/ResearchBible.Library`
- EF Core persistence in `src/ResearchBible.Library.EntityFramework`
- PostgreSQL integration and migrations in `src/ResearchBible.Library.EntityFramework.Postgres`
- HTTP API service in `src/ResearchBible.Library.Service`
- Local distributed orchestration via .NET Aspire in `src/ResearchBible.Aspire`

## Goals
- Provide clean domain-centric APIs for book and text-unit lifecycle operations.
- Keep domain logic independent from persistence and transport layers.
- Use PostgreSQL as the primary backing store.
- Keep observability and service defaults consistent across services.

## Current Scope
- Create/read book
- Add author to book
- Create/read/change text unit text
- Run DB migrations automatically on service startup
- Maintain unit tests for domain/application and EF mapping behavior

## Out of Scope (Current Baseline)
- Authentication/authorization
- Production-grade deployment manifests
- Rich client UI
- Full integration/end-to-end test coverage

## Constraints
- Target framework is `net10.0` (`Directory.Build.props`).
- Central package version management is enabled (`Directory.Packages.props`).
- Code quality settings enforce analyzers and treat warnings as errors.

## Success Criteria
- API endpoints remain stable and testable.
- Domain invariants are enforced by model behavior and tests.
- Persistence mapping stays aligned with domain changes.
- Migrations remain reliable for local/dev startup.
