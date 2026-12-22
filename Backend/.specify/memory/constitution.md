# Constitution — Student CRM

Non-negotiable rules for this codebase. Derived from `AGENTS.md` and the
implemented baseline; new work must follow them.

## 1. Clean Architecture

- Dependency direction is inward: `StudentCrm.Domain` has zero external
  dependencies; `StudentCrm.Application` depends only on `Domain`;
  `StudentCrm.Infrastructure` and `StudentCrm.Api` depend inward.
- SOLID: single-purpose, small, descriptively named classes/methods.
- No production code without unit tests in `tests/`. Every feature,
  endpoint, or fix ships with tests; run `dotnet test` before completion.
- Every source file under 150 lines. Split large handlers/services.

## 2. Stack

- .NET (ASP.NET Core controllers) + PostgreSQL (EF Core / Npgsql).
- `StudentCrm.Api` on port 8090 via `docker-compose.yml` (`postgres:17-alpine`,
  one-shot `db-seed` service, `api` service).
- JWT bearer auth (`Jwt:Secret` >= 32 bytes; dev fallback only).

## 3. Persistence & Liquibase

- Schema changes go through Liquibase changesets only — never
  `EnsureCreated()` or EF auto-migrations for schema updates.
- Never edit or delete an already-applied changeset; append a new,
  uniquely ID'd changeset. Every changeset has an explicit `<rollback>`.
- Conventions: snake_case tables/columns, `pk_`/`fk_`/`ix_` naming,
  `docs/liquibase.md` is the source of truth for changeset format.
- NOTE (baseline gap): the running API currently creates PascalCase tables
  via EF Core `EnsureCreated()` and a `seed.sql` mirror; the legacy
  snake_case Liquibase changelog in `StudentCrm.Infrastructure/Database/`
  is not part of that flow. Do not rely on it as the live schema.

## 4. Boundary Validation

- Validate inputs at the boundary (controller / Application layer).
- No magic strings or hardcoded configuration; use configuration.
