# Lab Safety Eligibility

Training records and access checks for shared laboratories. The application is an ASP.NET Core MVC
project backed by PostgreSQL.

## What it does

- Keeps training types and training records with validity periods.
- Groups labs into categories with required trainings.
- Checks whether a person is eligible for a lab category on a given date.
- Lists trainings that expire within 30 days.
- Supports time-limited exceptions approved by a coordinator.
- Records decisions in an audit log.

All data is synthetic. No real personal data is stored.

## Stack

- .NET 8
- ASP.NET Core MVC
- EF Core with Npgsql
- PostgreSQL 16
- xUnit, Moq, Coverlet
- Docker and Docker Compose
- GitHub Actions

## Repository layout

```text
SharedLibrary/          domain entities and repository interfaces
DataAccessLayer/        EF Core context, repositories, migrations, seed data
BusinessLayer/          eligibility rules and services
PresentationLayer/      MVC controllers, Razor views, Dockerfile
Testing/                unit and integration tests
docker/                 local configuration examples
docs/                   requirements, design notes, test evidence
.github/workflows/      CI, release, and deploy workflows
```

## Run locally

Requirements: .NET 8 SDK and PostgreSQL 16.

```bash
dotnet restore LabSafety.sln
dotnet build LabSafety.sln -c Release
dotnet test LabSafety.sln
dotnet run --project PresentationLayer
```

The default connection string points to `localhost:5432` with database `labsafety`, user
`postgres`, and password `postgres`. Override it with the `ConnectionStrings__Default` environment
variable.

The app applies EF Core migrations and seeds synthetic data on startup when the database is
reachable.

## Run with Docker

```bash
./docker/compose.sh up -d --build
```

The web app is available at `http://localhost:8080`. Health endpoint: `http://localhost:8080/health`.

Stop the stack:

```bash
./docker/compose.sh down
```

## Delivery flow

Changes are made on short-lived branches and merged through pull requests. `main` is protected:
pull request, one approval, and a green `ci / build-test` check are required. Merge commits are
used, not squash merges.

## Documentation

- `docs/project-plan.md` — delivery plan and milestones
- `docs/setup.md` — local and container setup
