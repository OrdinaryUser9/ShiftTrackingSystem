  # Shift Tracking System

A full-stack web application for managing shift reports and shift-to-shift handovers. Employees write a report for their shift (including the visitors who came in), then hand it over to a colleague on the next shift. Reports and handovers that nobody finishes in time are closed automatically.

The solution has two parts:

- **Backend:** ASP.NET Core Web API on .NET 10, organised in layers
- **Frontend:** Angular 22 single-page app (`angular-ui`)

---

## Features

- Create, edit and list **shift reports** with notes and a visitor log
- Track **visitors** per report (employee, contractor or visitor, with document name, entry and leave time)
- **Handovers:** send a report to a colleague, who can accept it with a note
- **Automatic closing** by background services:
  - Draft reports are marked `AutoSubmitted` 30 minutes after their shift ends
  - Pending handovers are marked `AutoCancelled` 30 minutes after their shift ends
  - Overnight shifts (for example 20:00 → 08:00) are handled correctly
- **Roles and permissions** management (users, roles, permissions, and their links)
- Login page and route protection in the frontend
- Soft-delete aware data layer

## Tech stack

| Area | Technology |
|---|---|
| Backend | .NET 10, ASP.NET Core Web API, C# |
| Data | Entity Framework Core 10, SQL Server, migrations |
| Application layer | MediatR (CQRS), AutoMapper |
| API docs | Built-in OpenAPI |
| Background work | .NET hosted `BackgroundService`s |
| Frontend | Angular 22 (standalone components, lazy-loaded routes), TypeScript, RxJS |
| UI | Angular Material and CDK, SCSS |
| Forms | Angular Reactive Forms |
| Testing / tooling | Vitest, Prettier |

## Architecture

```
ShiftTrackingSystem/
├── Domain/        # Entities and enums
├── Core/          # Generic repository abstractions (IAsyncRepository, EfBaseRepository, Entity base)
├── Application/   # Features (commands, queries, DTOs, mapping profiles), repository interfaces, exceptions
├── Persistence/   # DbContext, entity configurations, repositories, migrations
├── WebApi/        # Controllers, background services, Program.cs
└── angular-ui/    # Angular frontend
```

**Patterns used:** Clean/Onion layering, CQRS, Mediator, Repository (generic base repository), DTO and object mapping, Dependency Injection, Background Service, Route Guard and HTTP Interceptor (frontend).

## Domain model

| Entity | Description |
|---|---|
| `User` | Employee account (full name, username, email, badge code) |
| `Role`, `Permission`, `UserRole`, `RolePermission` | Role-based access model |
| `Shift` | Named shift with start and end time |
| `Report` | Shift report: date, note, creator, shift, status |
| `Visitor` | Visitor log entry belonging to a report |
| `Handover` | Report handed from a sender to an acceptor, with notes and status |

**Statuses**

| Enum | Values |
|---|---|
| `ReportStatus` | `IsDraft`, `IsSubmitted`, `IsApproved`, `AutoSubmitted` |
| `HandoverStatus` | `Pending`, `Accepted`, `AutoCancelled` |
| `VisitorType` | `Employee`, `Contractor`, `Visitor` |

---

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (current LTS) and npm
- SQL Server (local install or Docker)

### 1. Clone

```bash
git clone https://github.com/OrdinaryUser9/ShiftTrackingSystem.git
cd ShiftTrackingSystem
```

### 2. Start SQL Server (Docker example)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<your-strong-password>" \
  -p 1400:1433 --name sts-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

### 3. Configure the connection string

The API reads the connection string named `ProjectConnectionString`. Keep your real password out of source control by using user secrets:

```bash
cd WebApi
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:ProjectConnectionString" "Server=localhost,1400;Database=STS;User Id=sa;Password=<your-strong-password>;Trusted_Connection=False;MultipleActiveResultSets=True;Encrypt=False"
```

### 4. Apply migrations

From the repository root:

```bash
dotnet ef database update --project Persistence --startup-project WebApi
```

### 5. Run the API

```bash
dotnet run --project WebApi --launch-profile https
```

The API listens on `https://localhost:7231` (and `http://localhost:5116`). In Development the OpenAPI document is available at `/openapi/v1.json`.

### 6. Run the frontend

```bash
cd angular-ui
npm install
npm start
```

Open `http://localhost:4200`. The API base URL is set in `angular-ui/src/environments/environment.ts` (`apiUrl: 'https://localhost:7231/api'`). The API's CORS policy allows `http://localhost:4200`.

### Tests

```bash
cd angular-ui
npm test
```

---

## API overview

All controllers use the route `api/[controller]`. Most follow the same convention:

| Method | Route | Purpose |
|---|---|---|
| `GET` | `/GetAll` | List items |
| `GET` | `/GetById/{id}` | Get one item |
| `POST` | `/Create` | Create |
| `PUT` | `/Update` | Update |
| `DELETE` | `/Delete/{id}` | Delete |

| Group | Controllers |
|---|---|
| Authentication | `AuthController` (`POST /Login`) |
| Main | `ReportsController`, `HandoversController`, `ShiftsController`, `VisitorsController` |
| Authorization | `UsersController`, `RolesController`, `PermissionsController`, `UserRolesController`, `RolePermissionsController` |

Extra endpoints:

- Reports: `GET /GetByCreatorId/{creatorId}`
- Handovers: `GET /GetSentByUser/{userId}`, `GET /GetReceivedByUser/{userId}`, `GET /GetByReportId/{reportId}`

## Frontend overview

| Route | Screen |
|---|---|
| `/login` | Sign in |
| `/reports` | Report list with detail dialog |
| `/reports/create` | New report |
| `/reports/edit/:id` | Edit report |
| `/handovers` | Sent and received handovers |
| `/handovers/send/:reportId` | Send a report as a handover |

Frontend structure: `core/` (services, auth guard, HTTP interceptor), `features/` (auth, reports, handovers), `shared/` (navbar, user-picker dialog), `models/` (TypeScript models and enums).

---

## Roadmap

- Enforce JWT authentication and permission checks on the API
- Password hashing
- Unit and integration tests for the backend
- Dockerfile and docker-compose for one-command startup

## Contributing

Issues and pull requests are welcome. Please keep new backend features in the existing structure (a command or query with its DTOs and mapping profile under `Application/Features`).
