# FixLog

Management app for technicians and service providers: customers, work reports, and operating expenses, with each user's data isolated from everyone else's.

## Screenshots

<table>
  <tr>
    <td align="center"><b>Customers</b></td>
    <td align="center"><b>Expenses</b></td>
    <td align="center"><b>Reports</b></td>
  </tr>
  <tr>
    <td><img src="assets/screenshot1.png" width="220" alt="Customer list"/></td>
    <td><img src="assets/screenshot2.png" width="220" alt="Expense list"/></td>
    <td><img src="assets/screenshot3.png" width="220" alt="Report list"/></td>
  </tr>
  <tr>
    <td align="center"><b>New customer</b></td>
    <td align="center"><b>New expense</b></td>
    <td align="center"><b>New report</b></td>
  </tr>
  <tr>
    <td><img src="assets/screenshot4.png" width="220" alt="New customer form"/></td>
    <td><img src="assets/screenshot5.png" width="220" alt="New expense form"/></td>
    <td><img src="assets/screenshot6.png" width="220" alt="New report form"/></td>
  </tr>
  <tr>
    <td align="center" colspan="3"><b>Customer picker with search</b></td>
  </tr>
  <tr>
    <td colspan="3" align="center"><img src="assets/screenshot7.png" width="220" alt="Customer picker with search"/></td>
  </tr>
</table>

## Features

- Sign-up and login with JWT.
- Customers: create, edit, delete, and search when choosing one for a report.
- Work reports: customer, date, cost, and whether the work is completed and paid. The API can list the reports of a single customer.
- Operating expenses, with unit price, quantity, and total.
- Light and dark mode.
- Each user only sees and changes their own data; the API checks the owner in every operation.

## Stack

- **API**: ASP.NET Core 10, EF Core, FluentValidation, Serilog, JWT and BCrypt.
- **App**: Flutter (Windows, Linux, Android, iOS), Cubit, GetIt, go_router, dio.
- **Database**: PostgreSQL, with DbUp for migrations.

## Prerequisites

- Docker with Compose, for the API, its database, and the tests that use a real database.
- Flutter 3.50.4, for the app.
- .NET SDK 11.0.101 and the ASP.NET Core 10 runtime, only to develop the API.

## Getting started

1. Start the API and PostgreSQL from the root. The API creates the tables on its first run:

   ```bash
   docker compose up --build -d
   ```

2. Start the app:

   ```bash
   cd fix_log
   flutter pub get
   flutter run
   ```

The API listens on `http://localhost:5167`, and its documentation is at `http://localhost:5167/swagger`. PostgreSQL listens on port 5433. `docker compose down` stops both and keeps the data.

To run the API without Compose, see [fix-log-api/README.md](fix-log-api/README.md#configuration).

## Configuration

- **Compose**: it works without any configuration. To change ports, credentials, or the token signing key, copy [.env.example](.env.example) to `.env`.
- **API without Compose**: connection string, token signing key, and allowed origins. See the template in [fix-log-api/README.md](fix-log-api/README.md#configuration).
- **App**: the address of the API. See [fix_log/README.md](fix_log/README.md#configuration).

## Available commands

| Task | API (from `fix-log-api/`) | App (from `fix_log/`) |
| --- | --- | --- |
| Run | `dotnet run --project src --launch-profile http` | `flutter run` |
| Build | `dotnet build` | `flutter build <platform>` |
| Test | `dotnet test --solution fix-log-api.slnx` | `flutter test` |
| Static analysis | `dotnet format --verify-no-changes` | `flutter analyze` |

## Project structure

```text
fix-log/
  docker-compose.yml   API and PostgreSQL
  assets/              screenshots of this README
  docs/                project documentation
  fix-log-api/         ASP.NET Core API
  fix_log/             Flutter app
```

## Architecture

### API

The code is grouped by feature: `Auth`, `Customers`, `Expenses`, and `Reports`. Each request goes through these layers:

```text
Controller  →  Service  →  Repository  →  PostgreSQL
```

- **Controllers** only handle HTTP. Requests are validated before they reach them.
- **Services** hold the rules, such as a report only accepting a customer of the same user.
- **Repositories** are the only ones that query the database.
- **Errors**: a single handler turns every exception into a `ProblemDetails` response with a stable code, such as `CUSTOMER_NOT_FOUND`.
- **Logs**: structured, to the console and to a daily file. Every line of a request carries its `X-Correlation-Id`, which the response also returns.
- **Database**: DbUp applies versioned SQL scripts. EF Core only maps the tables; it never creates them.
- **Rate limiting**: sign-up and login accept a limited number of attempts per minute.

### App

The interface is grouped by feature, and the rest of the code by type:

```text
View  →  ViewModel (Cubit)  →  Repository  →  Service
```

- **Views** only draw the state of their Cubit. Each screen has its own.
- **Repositories** are the only source of each type of data. They turn HTTP failures into typed exceptions, so the interface never handles raw errors.
- **Services** only call the API.
- **Session**: `AuthRepository` keeps it in memory. When it ends or the API rejects it, the app returns to the login screen.
- **Unexpected errors** are caught globally and logged, so the app never stays on a blank screen.
- **Large windows**: lists and forms limit their width instead of stretching.

## API versioning

Every endpoint has its version in the path: `/api/v1/...`. A change that breaks existing clients is published under `/api/v2/...`, and `v1` stays available until they migrate.

The endpoints and the error format are in [fix-log-api/README.md](fix-log-api/README.md#endpoints).
