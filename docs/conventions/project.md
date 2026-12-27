# Project Conventions Overlay

Project-specific paths, decisions, and reference features built on top of `docs/conventions/base/`. Never duplicate rules from `base/` here — only add what is specific to this repository.

## Service layout & real paths

- `fix-log-api/` — ASP.NET Core API. Application project in `src/Api/`, SQL scripts in `src/Api/db/migration/`, tests in `tests/Api.Tests/`.
- `fix_log/` — Flutter app (Windows, Linux, Android, iOS).

## Per-project decisions

- **Does the Flutter app need multiple languages (enables `flutter_localizations` + `intl` + ARB files from day one)?** → No. The UI is Spanish only; strings live in `fix_log/lib/ui/core/strings.dart`.
- **Which identity provider issues auth tokens (e.g. Keycloak, Auth0, Entra ID, custom OIDC)?** → None external. The API issues its own JWTs and hashes passwords with BCrypt.
- **Data ownership**: every customer, expense, and report belongs to one user. Each read or write checks that owner, and a report can only reference a customer of the same user.
- **Exposes REST API**: `yes`

## Reference features ("Adding something new")

Copy these existing features when implementing new ones:

_None yet. The existing features predate these conventions, so don't copy their structure. Link the first one migrated to the `base/` layout here._

## Day-1 mechanical enforcement checklist

Wire these up during project bootstrap so tooling catches violations automatically instead of relying on prompt memory:

- [x] `.gitignore` lists `.env`, local secret/config overrides, build output, and dependency directories before the first commit.
- [x] No `Co-Authored-By` or AI-attribution trailers in commits.
- [x] Environment-specific config files with secrets are listed in `.gitignore`; placeholder template exists in the API's `README.md`.
- [x] SQL migrations run via versioned scripts in `db/migration/` (ORM auto-DDL / code-generated migrations disabled).
- [x] `pubspec.lock` committed.
- [x] `FlutterError.onError`, `PlatformDispatcher.instance.onError`, and release `ErrorWidget.builder` wired at startup.
- [ ] Shared `dio` client in `data/services/api_client.dart` with the `X-Correlation-Id` interceptor.
- [ ] `.editorconfig` enables `IDE0005` (unused usings) and `IDE0130` (namespace matches folder) as warnings, with `EnforceCodeStyleInBuild=true`.
- [x] `<GenerateDocumentationFile>true</GenerateDocumentationFile>` enabled in `.csproj` for OpenAPI XML comments, with `CS1591` in `<NoWarn>`.
- [ ] `packages.lock.json` enabled in `Directory.Build.props`, exact NuGet versions only, and `--locked-mode` in the Dockerfile.
- [x] `dotnet list package --vulnerable` documented/wired.
- [ ] DbUp (`dbup-postgresql`) with Postgres advisory lock, `IExceptionHandler` + `ProblemDetails`, FluentValidation action filter, and `DispatchProxy` operation logging decorator wired.
