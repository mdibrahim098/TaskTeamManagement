# Task & Team Management System (.NET 8, SQL Server 2022, CQRS, JWT, RabbitMQ, SignalR)

A mini task & team management system implementing your exact requirements.

## Features
- **Entities:** User, Team, Task, Notification
- **Auth:** JWT-based login, role-based authorization (Admin/Manager/Employee)
- **CRUD:** Users (Admin), Teams (Admin), Tasks (Manager create/update, Employees update status of own tasks)
- **Search & filter:** by status, assignedTo, team, due date; supports pagination & sorting
- **Swagger** with JWT Authorization
- **Logging:** Serilog to `/app/logs` (or `./logs` locally), rolling daily
- **Validation:** FluentValidation for DTOs
- **CQRS:** MediatR commands/queries
- **Global exception handling** middleware
- **Event-driven:** Publish `TaskCreated`/`TaskUpdated` to RabbitMQ queue `task.events`; a base consumer logs consumed messages
- **Real-time:** SignalR hub `/hubs/notifications` simulating notifications (assignment + completion)
- **Unit tests**
- **Docker:** docker-compose for API + SQL Server 2022 + RabbitMQ

## Default Users (seeded)
- Admin — `admin@demo.com` / `Admin123!`
- Manager — `manager@demo.com` / `Manager123!`
- Employee — `employee@demo.com` / `Employee123!`

## Run locally (no Docker)
1. Install .NET 8 SDK and SQL Server 2022.
2. Update `src/TaskTeamManagement.Api/appsettings.json` connection string if needed.
3. From `src/TaskTeamManagement.Api`, run:
   ```bash
   dotnet run
   ```
4. Open Swagger: http://localhost:5143/swagger
5. Login at `POST /api/auth/login`, copy the token, and click "Authorize" (Bearer).

## Run with Docker (recommended)
1. Ensure Docker is running.
2. In the repository root:
   ```bash
   docker compose up -d --build
   ```
3. Swagger: http://localhost:8080/swagger
4. RabbitMQ UI: http://localhost:15672 (guest/guest).

> The API uses `appsettings.Docker.json` automatically inside the container.

## Endpoints (high level)
- `POST /api/auth/login` — JWT login
- **Users** (Admin only): `GET /api/users`, `GET /api/users/{id}`, `POST /api/users`, `PUT /api/users/{id}`, `DELETE /api/users/{id}`
- **Teams** (Admin only for CUD): `GET /api/teams`, `POST /api/teams`, `PUT /api/teams/{id}`, `DELETE /api/teams/{id}`
- **Tasks**:
  - `GET /api/tasks/search` — filters: `status`, `assignedToUserId`, `teamId`, `dueDateFrom`, `dueDateTo`, paging & sorting
  - `POST /api/tasks` — Managers only (creates task + publishes event + notifies assignee)
  - `PUT /api/tasks/{id}` — Managers can update any; Employees can only update status of their own assigned tasks
  - `DELETE /api/tasks/{id}` — Managers/Admin
- **Notifications**
  - `GET /api/notifications/me` — get notifications for the current user
  - **SignalR hub:** `/hubs/notifications` use Bearer token as `?access_token=...`

## Pagination & Sorting
`GET /api/tasks/search?status=Todo&teamId={guid}&page=1&pageSize=20&sortBy=duedate&sortDirection=asc`

## Project Structure
```
src/
  TaskTeamManagement.Domain/         # Entities, enums, base
  TaskTeamManagement.Application/    # DTOs, CQRS, validators
  TaskTeamManagement.Infrastructure/ # EF Core, security, messaging
  TaskTeamManagement.Api/            # API controllers, middleware, SignalR
tests/
  TaskTeamManagement.Tests/          # Unit tests
```

## Unit Tests
From `tests/TaskTeamManagement.Tests`:
```bash
dotnet test
```

## Notes
- Change `Jwt:SecretKey` for production use.
- This sample seeds default users and a default team on startup.
- The RabbitMQ consumer just logs messages (base consumer). You can extend it to write a DB log if you wish.

  ## **Prerequisites**

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [SQL Server 2022](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code
- Optional: Docker (for containerization)

---

## **Setup & Run**

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd TaskTeamManagement
