# Active Context

## Current Focus
Memory Bank baseline was initialized/updated on 2026-04-22 after explicit `update memory bank` request.

## What Was Reviewed For This Update
- Root-level build/config files
- Project references and package topology
- Service bootstrap and Aspire orchestration
- Core module registration files
- Main API endpoints for Book/TextUnit
- Existing test files in domain/application/EF layers

## Current Development Snapshot
- API surface for book and text unit operations exists and is wired through MediatR.
- Persistence layer and Postgres migration wiring are in place.
- Domain test coverage is strongest around `Book` and `TextUnit` invariants.
- EF tests currently focus on `BookEntity` mapping behavior.

## Immediate Next Steps
1. Add/expand tests for API endpoint behavior and handler-query paths not covered yet.
2. Define an authentication and authorization strategy for non-anonymous access.
3. Harden local/production config split for database auth and secrets.
4. Keep Memory Bank synchronized after each non-trivial feature or architectural change.

## Active Decisions
- Keep Memory Bank concise and evidence-based from repository state.
- Treat this baseline as authoritative until superseded by code/config changes.

## Open Questions
- Preferred auth mechanism (JWT, API key, internal-only network)?
- Desired API versioning and compatibility policy?
- Is `compose.yaml` intended only for local dev or also CI integration?
