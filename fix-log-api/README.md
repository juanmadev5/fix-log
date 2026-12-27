# FixLog API

REST API of FixLog. It stores the customers, reports, and expenses of each user, and issues the access tokens the app uses.

## Folder contents

```text
fix-log-api/
  db/migration/     SQL scripts, applied in order by DbUp
  src/
    Composition/    registration of services and middleware
    Configuration/  typed settings, validated at startup
    ErrorHandling/  conversion of exceptions into error responses
    Features/       Auth, Customers, Expenses, and Reports
    Infrastructure/ password hashing and token issuing
    Logging/        correlation ID, request, and operation logs
    Persistence/    EF Core context and migration runner
    Security/       current user of the request
    Shared/         types several features use
    Validation/     request validation
  tests/
    Api.UnitTests/                  logic with mocked dependencies
    Infrastructure.IntegrationTests/ repositories against PostgreSQL
    Api.E2ETests/                   HTTP requests against the whole API
```

Every feature has the same folders: `Controllers`, `Dtos`, and `Validators` for the HTTP side, `Services` and `Domain` for the rules, and `Repositories` for data access.

## Configuration

`docker compose up`, from the root of the repository, starts the API already configured and with its database. The rest of this section is for running it without Compose, against your own PostgreSQL 16 with an empty database called `fixlog`.

`src/appsettings.json` holds the default values and no secrets. Create `src/appsettings.Development.json`, which Git ignores, with your own:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=fixlog;Username=<user>;Password=<password>"
  },
  "JwtSettings": {
    "Secret": "<random text of at least 32 characters>"
  },
  "Database": {
    "RunMigrations": true
  },
  "HttpsRedirection": {
    "Enabled": false
  },
  "CorsSettings": {
    "AllowedOrigins": ["http://localhost:3000"]
  }
}
```

The API doesn't start if a required setting is missing or invalid. Outside development, pass the same settings as environment variables, with `__` between levels: `JwtSettings__Secret`.

## Commands

Run them from `fix-log-api/`. The tests need Docker running, because they create their own PostgreSQL.

```bash
dotnet run --project src --launch-profile http
dotnet build
dotnet test --solution fix-log-api.slnx
dotnet format --verify-no-changes
dotnet list package --vulnerable --include-transitive
docker build -t fix-log-api .
```

The container listens on port 8080. Logs go to the console and to a daily file in `logs/`.

## Migrations

With `Database:RunMigrations` set to `true`, the API applies the pending scripts of `db/migration/` when it starts. An advisory lock keeps two instances from applying them at once.

## Endpoints

All of them are under `/api/v1`. Everything except creating a user and an access token needs the header `Authorization: Bearer <token>`.

| Method | Path | Action |
| --- | --- | --- |
| POST | `/users` | Create an account |
| GET | `/users/{id}` | Get your own account |
| POST | `/access-tokens` | Log in |
| GET, POST | `/customers`, `/expenses`, `/reports` | List or create |
| GET, PUT, DELETE | `/customers/{id}`, `/expenses/{id}`, `/reports/{id}` | Get, replace, or delete |

Lists accept `page` (default `1`) and `pageSize` (default `20`, maximum `100`), and return `items`, `page`, `pageSize`, `totalCount`, and `totalPages`. `/reports` also accepts `customerId`.

## Errors

Every error has the same shape, with a stable `code`:

```json
{
  "status": 422,
  "code": "VALIDATION_FAILED",
  "detail": "Request validation failed.",
  "fieldErrors": { "phoneNumber": "'Phone Number' must not be empty." },
  "fieldErrorCodes": { "phoneNumber": "REQUIRED" }
}
```

The `X-Correlation-Id` header of each response identifies the request in the logs.
