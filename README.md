# RespectCounter

RespectCounter is a work-in-progress web app for browsing public figures and their activities, then sharing comments and reactions.

## What it does

- Browse and search public figures, activities, and quotes.
- Filter and sort lists, including by tags.
- Register, sign in, and contribute people, activities, comments, and reactions.
- Let admins review and moderate submitted people and activities.

## Technology

- .NET 10, ASP.NET Core Web API, ASP.NET Core Identity
- Entity Framework Core and SQL Server
- MediatR and FluentValidation
- React 18, Vite, React Router, and React-Bootstrap
- Docker Compose, SQL Server 2022, and Nginx
- xUnit v3 with Microsoft.Testing.Platform; Moq for application unit tests

## Architecture

Project references define the backend dependency direction below. The React app calls the API over HTTP; it is not a .NET project reference.

```mermaid
graph TD
    Web["React app"] -->|HTTP /api| API["ASP.NET Core API"]
    API --> Application
    API --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
```

## Projects

| Project | Responsibility |
| --- | --- |
| [RespectCounter.API](./RespectCounter.API/README.md) | HTTP endpoints, authentication setup, and application startup |
| [RespectCounter.Application](./RespectCounter.Application/README.md) | Use cases, validation, DTOs, and persistence contracts |
| [RespectCounter.Domain](./RespectCounter.Domain/README.md) | Domain entities, statuses, and behavior |
| [RespectCounter.Infrastructure](./RespectCounter.Infrastructure/README.md) | EF Core persistence, identity services, and seed data |
| [RespectCounter.ReactApp](./RespectCounter.ReactApp/README.md) | Browser UI and API client |
| `tests/RespectCounter.Application.UnitTests` | Application handlers, validators, and shared helper tests |
| `tests/RespectCounter.Domain.UnitTests` | Domain behavior tests |
| `tests/RespectCounter.IntegrationTests` | API and persistence integration tests using SQL Server Testcontainers |

## Run with Docker Compose

Prerequisite: Docker Desktop (or Docker Engine with the Compose plugin).

From the repository root, build and start SQL Server, the API, and the frontend:

```powershell
docker compose up --build -d
```

Open the frontend at [http://localhost:3000](http://localhost:3000). The API Swagger UI is at [http://localhost:8080/swagger](http://localhost:8080/swagger). Compose starts the API in Development, applies database migrations, and enables demo data seeding.

To follow service logs or stop the containers:

```powershell
docker compose logs -f
docker compose down
```

SQL Server data is stored in the `mssql_data` volume and remains after `docker compose down`. To remove the database volume as well, run `docker compose down -v`; this permanently deletes its data. Compose uses demo credentials from the checked-in configuration, so do not reuse them outside local development.

## Run locally

Prerequisites: .NET 10 SDK, Node.js 22 or newer, and Docker (for the SQL Server container and integration tests).

1. Start the local database from the repository root and wait for SQL Server to become ready:

   ```powershell
   docker compose up -d db
   ```

2. Start the API using the included HTTP launch profile:

   ```powershell
   dotnet run --project .\RespectCounter.API --launch-profile http
   ```

   The development profile listens on `http://localhost:5292`. Swagger UI is at `http://localhost:5292/swagger`. The API applies EF Core migrations at startup. Development database and JWT settings are supplied by configuration; override them for your environment rather than reusing development values elsewhere.

3. In a separate terminal, install frontend dependencies and start Vite:

   ```powershell
   cd .\RespectCounter.ReactApp
   npm ci
   $env:VITE_API_URL = "http://localhost:5292"
   npm run dev
   ```

   Open `http://localhost:3000`. For bash, set the API URL with `VITE_API_URL=http://localhost:5292 npm run dev`.

The frontend's Vite proxy defaults to port 8080, so set `VITE_API_URL` when using the API's default `http` launch profile on port 5292.

## Tests

Run the unit test projects independently:

```powershell
dotnet test --project .\tests\RespectCounter.Domain.UnitTests
dotnet test --project .\tests\RespectCounter.Application.UnitTests
```

Integration tests start SQL Server with Testcontainers and therefore require Docker:

```powershell
dotnet test --project .\tests\RespectCounter.IntegrationTests
```

The frontend package currently defines `dev`, `build`, and `preview` scripts, but no `test` script.

## Technical decisions

- **MediatR use cases with a validation pipeline:** controllers dispatch application requests, keeping validation close to each use case. This adds a mediator and handler layer to follow.
- **EF Core migrations run at API startup:** convenient for local/demo setup, but the API needs a reachable database during startup.
- **Repository and unit-of-work contracts live in Application:** Infrastructure implements them, allowing use cases to depend on abstractions at the cost of additional types.

## Deployment and current limitations

`docker-compose.yml` describes SQL Server, API, and Nginx-served frontend services. The API Dockerfile uses .NET 10 images, and the frontend build uses Node.js 22.16. Compose and development settings contain local demo credentials and must not be used as production secrets.

The API still has unimplemented user-proposed update endpoints for people and activities. The frontend has an `App.test.js` file but no configured npm test command. There is no tracked CI workflow.
