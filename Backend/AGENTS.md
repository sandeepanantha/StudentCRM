## Engineering & Clean Code Rules

### 1. Testing (Mandatory)
- **No production code without unit tests.** Every new feature, endpoint, or bug fix must include corresponding unit tests in `tests/`.
- Write or update tests alongside implementation changes—never leave tests as a follow-up.
- Run `dotnet test` and confirm all tests pass before marking any task complete.

### 2. Clean Code & Architecture
- Enforce **Clean Architecture** dependency rules: `Domain` has zero external dependencies; `Application` depends only on `Domain`; `Infrastructure` and `Api` depend inward.
- Follow **SOLID** principles: keep classes and methods single-purpose, small, and descriptive.
- Keep every source file **under 150 lines**. Split large handlers, services, or endpoints into focused files.
- Validate inputs at the boundary (Minimal API / Application layer) and avoid magic strings or hardcoded configuration.

### 3. Database & Liquibase
- All schema changes must go through **Liquibase changesets**—never rely on EF Core `EnsureCreated()` or auto-migrations for schema updates.
- **Never edit or delete an already-applied changeset.** Always append a new, uniquely ID'd changeset for schema fixes or alterations.
- Include an explicit `<rollback>` block (or `--rollback` SQL comment) for every changeset.
- If detailed migration conventions exist in `docs/liquibase.md`, read it before creating a changeset.

### 4. Context & Execution Discipline
- Read only the specific files needed for the current step; never dump whole directories into context.
- Implement changes in small, verifiable increments and verify builds with `dotnet build` before moving on.
