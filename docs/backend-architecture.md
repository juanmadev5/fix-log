---
tags: [backend, aspnet-core, architecture]
---

# Backend Architecture — ASP.NET Core

## Vertical Slice Architecture


Organize code by feature and then by operation. Keep a small feature together until separate operation folders make it easier to navigate. See the [project layout](#project-structure) for an example.

- A feature controller handles routing, binding and HTTP status codes. Inject the operation it calls through the constructor.
- Keep the operation, its request and response DTOs, and any operation-specific validation or mapping together. An operation can use `AppDbContext` directly. Use an interface when a consumer needs a meaningful boundary, such as a payment provider.
- Put rules shared by operations on the feature model. For example, test whether an order can be cancelled directly on the order without starting an HTTP server or database. Exercise database queries and writes in integration tests.
- Keep types used by several operations in their feature. Move a contract or infrastructure component into a shared location when several features actually use it.

- **Wrap external systems behind a boundary**: never let an external API's, payment gateway's, or third-party SDK's own field names, shapes, or error codes leak past the layer that talks to it. Define a model this app owns and convert at the edge — if the external service changes its contract, only the conversion code changes, not every consumer across the app.

```csharp
  // Bad — the payment provider's response shape leaks into application code
  public class OrderService
  {
      public async Task ConfirmPaymentAsync(Guid orderId)
      {
          var response = await _stripeClient.GetPaymentIntentAsync(orderId.ToString());
          if (response.status == "succeeded") { /* ... */ } // provider's own field/values
      }
  }

  // Good — a boundary converts the provider's shape into a type this app owns
  public interface IPaymentGateway
  {
      Task<PaymentResult> GetPaymentResultAsync(Guid orderId);
  }

  public class StripePaymentGateway : IPaymentGateway
  {
      public async Task<PaymentResult> GetPaymentResultAsync(Guid orderId)
      {
          var response = await _stripeClient.GetPaymentIntentAsync(orderId.ToString());
          return response.status switch
          {
              "succeeded" => PaymentResult.Succeeded,
              "requires_payment_method" => PaymentResult.Failed,
              _ => PaymentResult.Pending,
          };
      }
  }
```

- **Make invalid states unrepresentable**: design types so a value that shouldn't exist can't be constructed, instead of relying on runtime checks scattered across the app. If a field is only meaningful once an order is paid, model a dedicated `PaidOrder` where that field is non-nullable, instead of a nullable field on `Order` that every consumer has to null-check and guess about.

```csharp
  // Bad — PaidAt is nullable on every Order, every consumer must guess/null-check
  public class Order
  {
      public OrderStatus Status { get; set; }
      public DateTime? PaidAt { get; set; }
  }

  // Good — a paid order is its own type where PaidAt is guaranteed to exist
  public record PendingOrder(Guid Id, IReadOnlyList<OrderItem> Items);
  public record PaidOrder(Guid Id, IReadOnlyList<OrderItem> Items, DateTime PaidAt);
```

## Project structure


Use [Vertical Slice Architecture](#vertical-slice-architecture) in one ASP.NET Core application project. Group endpoints by feature using Controllers with `[ApiController]` and attribute routing. For example, the orders feature owns its controller and entity. Its create and cancel operations each have their own folder as they grow.

```text
src/Api/
  Api.csproj
  Program.cs
  Features/Orders/
    OrdersController.cs
    Order.cs
    Create/
      CreateOrder.cs
      CreateOrderRequest.cs
      CreateOrderResponse.cs
    Cancel/
      CancelOrder.cs
  Persistence/AppDbContext.cs
  db/migration/
tests/Api.Tests/Features/Orders/Cancel/CancelOrderTests.cs
```


The current solution still has Api, Application, Domain and Infrastructure projects. The layout above guides new and migrated features. Preserve the published routes, payloads and migration history when moving an operation.

## Configuration & secrets


- `appsettings.json`, `appsettings.Development.json`, and any other environment-specific variant hold **real, environment-specific values** (connection strings, credentials, API keys) — they are never committed with those values in place, same as `.env` on the frontend (see [git-conventions](git-conventions.md)). Add them to `.gitignore`.
- Instead, the backend project root has a **`README.md` documenting a template** for both `appsettings.json` and `appsettings.Development.json` — every key the app expects, with placeholder values (e.g. `"Default": "Host=localhost;Port=5432;Database=<db_name>;Username=<user>;Password=<password>"`) — so a new developer (or agent) can copy the template and fill in real local values without guessing the config's shape. See [readme-conventions](readme-conventions.md) for when a per-service README like this one is warranted.
- This is the ASP.NET Core equivalent of the `.env`/`.env.example` pattern, adapted because JSON config here is layered across two files rather than one — a README is what documents the combined shape, since there isn't a single `.example` file that covers both.

## API style — Controllers

Exposed via **Controllers** (`[ApiController]` + attribute routing) — never Minimal APIs.

- **Every endpoint must be explicitly and clearly identifiable**: every `[HttpGet]`/`[HttpPost]`/`[HttpPut]`/`[HttpDelete]` gets an explicit route template (e.g. `[HttpGet("{id}")]`), never left bare relying on the class-level route to carry the whole path.
- Reference actions via `nameof()` (`CreatedAtAction(nameof(GetById), ...)`), never a magic string.
- DTOs are explicit and separate from domain entities — never expose an EF Core entity directly through the API.
- Use `IOptions<T>`, never `IConfiguration["Some:Key"]` scattered through the codebase.

## Wire format — `snake_case`, no exceptions

**Every field on the wire — request body, response body, and query parameter — is `snake_case`, no exceptions:**

- `JsonNamingPolicy.SnakeCaseLower` is the global `PropertyNamingPolicy` via `AddControllers().AddJsonOptions(...)` in `Program.cs`. DTO properties stay PascalCase in C# — the naming policy converts them at the wire boundary.
- This only covers the MVC request/response body. It does **not** cover query-string parameter binding (`[FromQuery]` binds by the literal C# parameter name) and it is **not** automatically used by a raw `HttpResponse.WriteAsJsonAsync(...)` call outside the controller pipeline — see [error-handling.md](error-handling.md#backend-aspnet-core) for why `GlobalExceptionHandler` has to pass the same `JsonSerializerOptions` explicitly. Any new place that writes JSON outside a controller action needs the same explicit wiring.
- It also does **not** drive the generated OpenAPI schema (`/openapi/v1.json`, the Scalar UI) — per Microsoft's own docs, MVC's `JsonOptions` has "no" influence on OpenAPI schema generation; only `Microsoft.AspNetCore.Http.Json.JsonOptions` does. `Program.cs` configures that one too (`builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(...)`, same `PropertyNamingPolicy` and enum converter), specifically so the published API docs describe the same `snake_case` contract the API actually speaks instead of a stale camelCase one. Keep both configured together — there's no single config surface for all three (body, OpenAPI schema, raw `WriteAsJsonAsync`) in ASP.NET Core.
- Query params that aren't already snake_case in their C# parameter name get an explicit `[FromQuery(Name = "page_size")]` (see the three list endpoints) rather than renaming the C# parameter itself.
- Enums serialized as strings (`JsonStringEnumConverter`), never raw ints — already correct in this codebase.
- Pagination query params: `page` (1-based, default `1`), `page_size` (default `20`, max `100`).
- Pagination envelope:

```json
{
  "items": [ ... ],
  "page": 1,
  "page_size": 20,
  "total_count": 137,
  "total_pages": 7
}
```

## REST API design

Each operation defines its own request and response DTOs for HTTP bodies. Map explicitly and keep persistence entities internal. Route-only requests and 204 responses need no body DTO. Share pagination types, limits and query names in `Shared/Pagination/` across features.

- URLs represent resources (nouns), never actions — `POST /api/v1/customer`, `DELETE /api/v1/customer/{id}`.
- Plural-or-singular naming stays **consistent** across the whole API (this repo uses the singular resource segment — `customer`, `expense`, `report` — keep that consistent for any new resource).
- `GET` read-only/idempotent/cacheable; `POST` create; `PUT` full replace; `DELETE` remove. Don't use `GET`/`PUT` for anything non-idempotent.
- Status codes carry meaning: `200` read/update, `201` creation (with `Location`), `204` no-content action, `400` malformed request, `401`/`403` auth, `404` not found, `409` conflict, `422` validation, `500` unhandled.
- Query parameters — never path segments — for anything optional (filtering, sorting, pagination): `GET /api/v1/report?status=completed&page=2`, never `/api/v1/report/status/completed`.
- **Every endpoint that returns a collection is paginated, no exceptions.**
- Filters are query params named after the field they filter, applied server-side before pagination.

## API documentation — OpenAPI, no exceptions

**Every endpoint must be documented via OpenAPI.**

- **`Microsoft.AspNetCore.OpenApi`** (`AddOpenApi()` / `app.MapOpenApi()`) generates the document.
- Use Swagger UI (`Swashbuckle.AspNetCore.SwaggerUI`) at `/swagger`. Configure `app.UseSwaggerUI(options => options.SwaggerEndpoint("../openapi/v1.json", "API v1"))` alongside `MapOpenApi()`. The current application still serves Scalar at `/scalar/v1`.
- XML doc comments (`/// <summary>`) on every action, plus `[ProducesResponseType]` for every status the action can actually return:

```csharp
/// <summary>Creates a report for the authenticated user's customer.</summary>
[HttpPost("")]
[ProducesResponseType(typeof(ReportResponse), StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
public async Task<IActionResult> Create(CreateReportRequest request) { ... }
```

- `<GenerateDocumentationFile>true</GenerateDocumentationFile>` must be set in `Api.csproj` so XML comments flow into the generated document.
- Non-trivial DTO properties (units, format, constraints) get a doc-comment too — same restraint as [engineering-principles](engineering-principles.md#comments): not mechanically on every property.

## API versioning — URL path, no exceptions

**Every endpoint is versioned via the URL path (`/api/v1/...`).**

- Put the major version directly in the controller route, e.g. `[Route("api/v1/report")]`. Existing controllers resolve v1 through Asp.Versioning. Keep their public URLs compatible.

- Additive changes (new optional field, new endpoint) ship on the existing version. A breaking change (removed/renamed field, changed status code/semantics) bumps the major segment (`v1` → `v2`), keeping `v1` alive until clients migrate.

## Authentication & authorization

- ASP.NET Core's own built-in middleware: `Microsoft.AspNetCore.Authentication.JwtBearer` for token validation, policy-based `[Authorize]`. No custom auth scheme.
- This app issues its own JWTs (`AuthService` + `JwtSettings`), hashed with BCrypt (`BcryptSettings`) — there is no external identity provider.
- **Per-resource authorization on every operation**: every read/write checks the resource belongs to the authenticated user — including cross-entity relations (a `Report` can only reference a `Customer` the same user owns). This is the app's core security invariant; treat any new endpoint missing this check as a blocking review finding.

## Data access

- **EF Core** as ORM/query layer only — entity configuration via **Fluent API** (`IEntityTypeConfiguration<T>` in `Infrastructure/Data/Configurations/`), never data annotations. Table/column naming follows Postgres `snake_case`, configured explicitly.
- **Schema changes never go through `dotnet ef migrations`.** **DbUp** with hand-written, versioned SQL scripts is mandatory:
  - Scripts live in `fix-log-api/src/Infrastructure/db/migration/`, named `V{number}__{description}.sql`, zero-padded, strictly sequential.
  - **A script that's already shipped is never edited** — a later schema change is a new script.
  - Embedded as assembly resources in `Infrastructure.csproj`, applied at startup gated by `RunMigrations`, wrapped in a Postgres advisory lock (already implemented in `Program.cs` with key `851201`) so concurrent replicas don't race.
  - EF Core's Fluent API configuration describes the schema the SQL scripts already created — it never generates one.

### Transactions in feature operations
The operation that coordinates a business change owns the save. For example, `CreateOrder` updates a tracked product's stock and adds the order using the same `AppDbContext`, then calls `SaveChangesAsync(ct)` once. Helpers stage their changes on that context and leave the save to the caller. A read-only operation needs no save.

EF Core wraps the writes from that save in one transaction. If inserting the order fails, the stock update rolls back too. Reads performed before the save are outside its automatic transaction, so stock reservations under concurrent requests also need concurrency control.

When an operation requires multiple saves that must succeed together, open a transaction with `await using` and `BeginTransactionAsync(ct)` before the first save. Call `CommitAsync(ct)` only after the final save succeeds. If an exception exits the scope before commit, disposing the transaction rolls it back.

In the feature layout, embed DbUp scripts from `db/migration/` in the API assembly and pass that assembly to DbUp.

## Caching

No cache is in use yet. If one is introduced: **Redis** (`Microsoft.Extensions.Caching.StackExchangeRedis` / `IDistributedCache`), every entry with an explicit TTL, never a replacement for Postgres as the system of record.

## Validation

**FluentValidation**, one validator per request/command, decoupled from the DTO itself (`Application/Validators/`).

## Request flow

No mediator library. Feature controllers inject operations directly via constructor injection — ASP.NET Core's own DI container, no external library.

## Rate limiting

`AddRateLimiter` with a fixed-window limiter (`"auth"`, 5 requests/minute) applied to `register`/`login` — already implemented in `Program.cs`. Apply the same pattern (a named limiter + `[EnableRateLimiting("name")]`) to any other endpoint that needs abuse protection.

## Static analysis

Mandatory before considering any backend task done:

- `dotnet build` — Roslyn analyzers, clean, no new warnings.
- `dotnet format --verify-no-changes` — style/`.editorconfig` compliance, no modification.

## Error handling, logging, and testing

See [error-handling](error-handling.md#backend-aspnet-core) and [testing](testing.md#backend-aspnet-core).
