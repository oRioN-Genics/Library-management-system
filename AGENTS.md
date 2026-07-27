# Project guidance

## Architecture

- Keep dependencies inward: Desktop depends on Application and Infrastructure; Infrastructure depends on Application and Domain; Application depends on Domain; Domain has no project dependencies.
- Keep domain entities and rules free of WPF and Entity Framework dependencies.
- Put persistence and SQLite transaction behavior in Infrastructure.
- Keep WPF behavior in view models. Code-behind is limited to view initialization and purely visual behavior.
- Use short-lived contexts through `IDbContextFactory<LibraryDbContext>`.

## Coding and testing

- Target .NET 8 and enable nullable reference types.
- Use asynchronous EF Core APIs and cancellation tokens for database work.
- Use `TimeProvider` for business time.
- Preserve circulation history and restrict destructive cascades.
- Add or update xUnit tests for every business-rule change. Relational tests use SQLite, not EF InMemory.
- Run restore, Release build, tests, and `dotnet format --verify-no-changes` before committing.
- Do not add tutorial comments, decorative regions, placeholder TODOs, generated-looking comments, commented-out code, or references to code-generation tools.

## Git

- Use concise, one-line Conventional Commit subjects such as `feat: add reservation queue`.
- Each commit must be a coherent, working change.
- Inspect staged files and exclude secrets, databases, `bin`, `obj`, `.vs`, and test output.
- Do not rewrite existing commits.
