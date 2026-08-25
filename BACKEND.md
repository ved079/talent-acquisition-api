# Talent Acquisition — Backend API

A RESTful Web API for managing job requisitions, built with ASP.NET Core 9 and SQLite.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 9 |
| Framework | ASP.NET Core Web API |
| ORM | Entity Framework Core 9 |
| Database | SQLite (file-based, zero config) |
| Validation | FluentValidation 11 |
| API Docs | Swagger / OpenAPI (Swashbuckle) |

---

## Getting Started

**Prerequisites:** [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

```bash
cd TalentAcquisition.Api
dotnet run
```

The API starts at `https://localhost:7000` (or `http://localhost:5000`).  
The SQLite database file (`ta.db`) is created automatically on first run — no setup needed.  
Swagger UI is available at `https://localhost:7000/swagger`.

---

## Project Structure

```
TalentAcquisition.Api/
├── Controllers/
│   ├── RequisitionsController.cs   # CRUD + status, clone, export
│   └── ActivityLogController.cs    # Audit log endpoints
├── Models/
│   ├── Requisition.cs              # Main entity
│   ├── ActivityLogEntry.cs         # Audit log entry
│   └── ApiResponse.cs              # Consistent response envelope
├── Services/
│   ├── RequisitionService.cs       # Business logic + DB queries
│   ├── ActivityLogService.cs       # Audit log writes/reads
│   └── ExportCsvService.cs         # CSV export generation
├── Validators/
│   └── RequisitionValidator.cs     # FluentValidation rules
├── Data/
│   └── AppDbContext.cs             # EF Core DbContext
├── Enums/
│   └── RequisitionStatus.cs        # Status enum
├── Migrations/                     # EF Core migration files
├── appsettings.json                # Connection string config
└── Program.cs                      # App bootstrap + DI setup
```

---

## API Endpoints

All responses are wrapped in a consistent envelope:
```json
{ "success": true, "data": {}, "message": "...", "statusCode": 200 }
```

### Requisitions — `api/requisitions`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/requisitions` | List all requisitions (ordered by last updated) |
| GET | `/api/requisitions/{id}` | Get a single requisition by ID |
| POST | `/api/requisitions` | Create and submit a new requisition |
| PUT | `/api/requisitions/{id}` | Update an existing requisition |
| PUT | `/api/requisitions/{id}/status` | Update status only |
| POST | `/api/requisitions/{id}/clone` | Clone a requisition as a new draft |
| DELETE | `/api/requisitions/{id}` | Delete a requisition |
| GET | `/api/requisitions/counts` | Count of requisitions per status |
| GET | `/api/requisitions/export` | Download all requisitions as a CSV file |

### Activity Log — `api/activitylog`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/activitylog` | Get full audit log |
| GET | `/api/activitylog/requisition/{id}` | Get log entries for a specific requisition |
| DELETE | `/api/activitylog` | Clear all log entries |

---

## Data Model

### Requisition

| Field | Type | Notes |
|---|---|---|
| `id` | GUID | Primary key, auto-generated |
| `requisitionNumber` | string | Auto-generated (e.g. `REQ-2026-Engineering-00001`) |
| `status` | enum | Draft, Submitted, UnderReview, Approved, Rejected, Closed, Cancelled |
| `positionTitle` | string | Max 100 chars |
| `department` | string | Max 50 chars |
| `hiringManager` | string | Max 100 chars |
| `location` | string | Max 100 chars |
| `requiredSkills` | string | Comma-separated, max 500 chars |
| `experience` | int | Years (0–30) |
| `budget` | decimal | Annual budget in USD |
| `contractDuration` | int | Months |
| `numberOfPositions` | int | Min 1 |
| `priority` | string | Low / Medium / High / Critical |
| `expectedJoiningDate` | string | Date string |
| `createdAt` | DateTime | UTC, set on create |
| `updatedAt` | DateTime | UTC, updated on every change |
| `version` | int | Increments on every update |

### Requisition Number Format
Auto-generated on create: `REQ-{YEAR}-{DEPARTMENT}-{SEQUENCE}`  
Example: `REQ-2026-Engineering-00003`

---

## Validation Rules

All POST/PUT requests to `/api/requisitions` are validated:

- Position Title — required, max 100 chars
- Department, Hiring Manager, Location, Priority, Expected Joining Date — required
- Required Skills — at least one skill required
- Experience — 0 to 30 years
- Budget — must be greater than 0
- Contract Duration, Number of Positions — must be greater than 0

Validation errors return HTTP 400 with a descriptive message.

---

## Configuration

`appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=ta.db"
  }
}
```

To use a different database path, update `DefaultConnection`.  
CORS is pre-configured to allow requests from `http://localhost:4200` (Angular dev server).
