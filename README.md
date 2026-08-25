# TalentAcquisition.Api

ASP.NET Core 9 Web API backend for the Siemens Talent Acquisition Requisition Management system.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Windows: `winget` (for automated setup)

## Quick Start (automated)

If the .NET SDK is not installed, run the self-contained setup script — it installs
the SDK via winget, applies EF Core migrations, and starts the API:

```powershell
.\setup.ps1
```

## Manual Setup

```bash
cd TalentAcquisition.Api
dotnet restore
dotnet ef database update   # applies Migrations/20240101000000_InitialCreate.cs
dotnet run
```

The initial migration (`Migrations/20240101000000_InitialCreate.cs`) creates the
`Requisitions` and `ActivityLogs` tables and is applied automatically on startup
via `db.Database.Migrate()` in `Program.cs`.

The API starts at `http://localhost:5200` (HTTP) and `https://localhost:7200` (HTTPS).

Swagger UI is available at `http://localhost:5200/swagger`.

## Database

SQLite via Entity Framework Core. The database file `ta.db` is created automatically on first run.

## API Endpoints

| Method | Endpoint                         | Description                     |
|--------|----------------------------------|---------------------------------|
| GET    | `/api`                           | API info                        |
| GET    | `/api/requisitions`              | List all requisitions           |
| GET    | `/api/requisitions/:id`          | Get requisition by ID           |
| POST   | `/api/requisitions`              | Create requisition              |
| PUT    | `/api/requisitions/:id`          | Update requisition              |
| PUT    | `/api/requisitions/:id/status`   | Update requisition status       |
| POST   | `/api/requisitions/:id/clone`    | Clone requisition               |
| DELETE | `/api/requisitions/:id`          | Delete requisition              |
| GET    | `/api/requisitions/counts`       | Get counts by status            |
| GET    | `/api/requisitions/export`       | Export requisitions as CSV      |
| GET    | `/api/activity-log`              | Get all activity log entries    |
| DELETE | `/api/activity-log`              | Clear activity log              |

All responses return JSON envelope: `{ data, error, status, message }`

## CORS

CORS is enabled for the Angular dev server origin `http://localhost:4200`.
