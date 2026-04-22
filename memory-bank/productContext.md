# Product Context

## Why This Project Exists
ResearchBible models scripture-like content with strong domain rules, where books and text units are first-class entities. The project emphasizes correctness of domain behavior and persistence consistency over UI complexity.

## Primary Problems Solved
- Consistent creation and retrieval of book metadata and structure.
- Structured storage of text units tied to a book/chapter/text-unit number.
- Safe domain updates (for example, changing text unit text and adding book authors).
- Automatic database schema evolution through migrations.

## Who Uses It
- Backend developers extending domain logic and endpoints.
- Integrators consuming HTTP API endpoints.
- QA/test engineers validating domain invariants and EF mappings.

## User Experience Goals
- Predictable API behavior with clear HTTP status codes.
- Fast local bootstrap using Aspire + PostgreSQL.
- Transparent error handling for domain/optimistic concurrency exceptions.

## Functional Baseline (Observed)
- Book endpoints:
  - `POST /api/book`
  - `GET /api/book/{Id}`
  - `POST /api/book/authors`
- TextUnit endpoints:
  - `POST /api/textunit`
  - `GET /api/textunit/{Id}`
  - `POST /api/textunit/{Id}`

## Product Risks
- Endpoints are currently `AllowAnonymous()`.
- Local compose setup uses permissive DB auth defaults (dev-friendly, not production-safe).
- No explicit API versioning strategy documented yet.
