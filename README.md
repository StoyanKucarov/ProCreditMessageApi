# ProCreditMessageApi

A minimal web API for ingesting SWIFT MT103 (single customer credit transfer) messages, parsing them into structured fields, and persisting them to SQLite.

## Design constraints

- No third-party SWIFT/MT parsing library - MT103 block/field parsing (`Parsing/BlockSplitter.cs`, `Parsing/MT103Parser.cs`) is hand-rolled.
- No Entity Framework - data access (`Data/SqliteConnectionFactory.cs`, `Data/Repository.cs`) uses `Microsoft.Data.Sqlite` directly with parameterized SQL.
- No authentication/authorization - all endpoints are open by design.
- Logging via NLog (`nlog.config`), writing to console and `logs/mt103api-{date}.log`.

## Requirements

- .NET 10 SDK

## Running the API

```
dotnet run
```

By default the app listens on:
- HTTP: `http://localhost:5022`
- HTTPS: `https://localhost:7077`

Interactive API documentation (Swagger UI) is available at `/swagger` once the app is running.

The SQLite database file (`mt103.db`) and its schema are created automatically on startup if they don't already exist. The connection string is configured via `ConnectionStrings:Mt103Db` in `appsettings.json` and defaults to `Data Source=mt103.db`.

## API

| Method | Route                  | Description                                             |
|--------|-------------------------|----------------------------------------------------------|
| POST   | `/api/mt103/upload`    | Upload a raw MT103 text file (multipart form, field `file`). Parses and stores the message; returns its generated ID. |
| GET    | `/api/mt103/{id}`      | Fetch a single stored message by ID.                     |
| GET    | `/api/mt103`           | List all stored messages, most recent first.             |

A message that is missing any of the required fields (`20`, `23B`, `32A`, `50A/K/F`, `59/59A/59F`, `71A`) is rejected with `422 Unprocessable Entity`.

## Project layout

```
Controllers/   MT103Controller - upload/query endpoints
Parsing/       Block splitting and field-level MT103 parsing
Data/          SQLite connection factory and repository (raw ADO.NET, no ORM)
models/        MT103Message data model
nlog.config    NLog targets/rules
```
