# University Tasks API

ASP.NET Core Web API built on top of an existing SQL Server database using EF Core Database First workflow.

## Tech Stack

- .NET 9
- ASP.NET Core Web API (controllers)
- Entity Framework Core 9 (Database First)
- SQL Server
- Swagger UI (Swashbuckle)

## Project Structure

```
WebApplication5/
  Controllers/          # API controllers
  Data/                 # EF Core DbContext (scaffolded)
  DTOs/                 # Request/response data transfer objects
  Models/               # EF Core entity classes (scaffolded)
  ModelExtensions/      # Partial classes extending scaffolded entities
  Services/             # Business logic
```

## Database Setup

### Option 1 — Docker

```yaml
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: apbd_lecture9_db_first
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "YourStrongPassword123!"
    ports:
      - "14333:1433"
```

```bash
docker compose up -d
docker cp WebApplication5/zadanie_1_db_first_university_tasks_setup.sql apbd_lecture9_db_first:/tmp/setup.sql
docker exec -it apbd_lecture9_db_first /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P "YourStrongPassword123!" -C \
  -i /tmp/setup.sql
```

### Option 2 — Local SQL Server

Run `zadanie_1_db_first_university_tasks_setup.sql` in Azure Data Studio or SSMS.

## Running the API

```bash
cd WebApplication5
dotnet run
```

Swagger UI: `https://localhost:{port}/swagger`

## Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/courses` | List courses. Query: `activeOnly=true` |
| GET | `/api/courses/{id}/assignments` | List assignments for a course. Query: `publishedOnly=true` |
| GET | `/api/students/{id}/dashboard` | Student details with enrollments and submissions |
| POST | `/api/submissions` | Create a new submission |
| PUT | `/api/submissions/{id}/grade` | Grade a submission |
| DELETE | `/api/submissions/{id}` | Delete an ungraded submission |

## Business Rules

**Create submission**
- Student must exist and be active
- Assignment must exist and be published
- Student must be enrolled in the course with status `Active` or `Completed`
- Duplicate submissions return `409 Conflict`
- `RepositoryUrl` must start with `https://`
- Status set to `Late` if past due date, otherwise `Submitted`

**Grade submission**
- Score must be between `0` and `MaxPoints`
- Status set to `Graded`

**Delete submission**
- Graded submissions cannot be deleted — returns `400`
- Success returns `204 No Content`

## Re-scaffolding

After schema changes, re-run (requires a running database):

```bash
dotnet ef dbcontext scaffold \
  "Server=localhost,14333;Database=ApbdLecture9Db;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True" \
  Microsoft.EntityFrameworkCore.SqlServer \
  --context UniversityTasksDbContext \
  --context-dir Data \
  --output-dir Models \
  --no-onconfiguring \
  --force
```

> Do not edit files in `Models/` or `Data/` directly. Use `ModelExtensions/` for custom logic.
