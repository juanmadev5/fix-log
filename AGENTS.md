# fix-log — Agent Guide

This file is the entry point for any agent working in this repository. It doesn't restate the architecture already covered in the root [README.md](README.md) — read that first for the stack, the folder layout, and the API endpoint table. This file points at the project's own conventions in [`docs/`](docs/), self-contained — no live dependency on any external conventions repository.

## Repository shape

Two independent projects in one repo:

- **`fix-log-api/`** — backend, ASP.NET Core 10. Follow the [vertical slice conventions](docs/backend-architecture.md#vertical-slice-architecture).
- **`fix_log/`** — frontend, Flutter (Windows, Linux, Android, iOS), UI/Domain/Data (MVVM).

## Reading order

1. **[docs/engineering-principles.md](docs/engineering-principles.md)** — naming, DRY/SOLID, comments, magic values, definition of done, scope discipline, ask-vs-assume. Applies to both projects.
2. **[docs/git-conventions.md](docs/git-conventions.md)**, **[docs/dependency-management.md](docs/dependency-management.md)**, **[docs/testing.md](docs/testing.md)**, **[docs/error-handling.md](docs/error-handling.md)**, **[docs/code-review.md](docs/code-review.md)** — cross-cutting rules, each with a backend and a frontend section where the mechanism differs.
3. For packaging and setup, follow [Docker](docs/docker.md) and [README conventions](docs/readme-conventions.md). For Flutter UI changes, also read [responsive design](docs/responsive-design.md).
4. Whichever side the task touches:
   - Backend: **[docs/backend-architecture.md](docs/backend-architecture.md)**, **[docs/backend-coding-standards.md](docs/backend-coding-standards.md)**, **[docs/backend-sources.md](docs/backend-sources.md)**.
   - Frontend: **[docs/frontend-architecture.md](docs/frontend-architecture.md)**, **[docs/frontend-coding-standards.md](docs/frontend-coding-standards.md)**, **[docs/frontend-sources.md](docs/frontend-sources.md)**.

## Decisions already made — don't re-ask

- **No i18n.** The Flutter app is Spanish-UI-only, deliberately, with no `flutter_localizations`/ARB layer. See [docs/frontend-architecture.md](docs/frontend-architecture.md#internationalization-i18n).
- **No mediator library, no Minimal APIs, no EF Core Migrations** — Controllers + DbUp, per [docs/backend-architecture.md](docs/backend-architecture.md).
- **No crash-reporting service** wired up yet (deliberate current scope) — see [docs/error-handling.md](docs/error-handling.md#crash-reporting).
- **No cache layer yet.** If one is introduced, it's Redis per [docs/backend-architecture.md](docs/backend-architecture.md#caching) — never a substitute for Postgres as the system of record.

The root Docker Compose file starts the API and PostgreSQL together. Keep its health check, named volume and environment template in sync with the API.

## Verification

- From `fix-log-api/`, run `dotnet build`, `dotnet format --verify-no-changes` and `dotnet test`. Docker must be running for integration tests. Each resource suite starts its own PostgreSQL container and exercises the operations over HTTP.
- From `fix_log/`, run `dart format --set-exit-if-changed --output=none lib test`, `flutter analyze` and `flutter test`.

## API contracts

- Controllers use literal `api/v1/...` routes. Inspect the generated document at `/openapi/v1.json` and Swagger UI at `/swagger` in Development.
- Each operation owns its request, response, validation and save. Shared pagination is in `src/Api/Shared/Pagination/`. The DbUp scripts are embedded from `src/Api/db/migration/`.
- Keep request and response JSON, query parameters and validation fields in `snake_case`. MVC JSON options govern controller bodies. HTTP JSON options govern OpenAPI schemas. The exception handler uses the configured serializer.
- Set the correlation header in `OnStarting` so error responses retain it when the exception handler resets the response.
