# Setup

## Prerequisites

- .NET 8 SDK
- PostgreSQL 16, or Docker
- Git

## Local development

```bash
dotnet restore LabSafety.sln
dotnet build LabSafety.sln -c Release
dotnet test LabSafety.sln
dotnet run --project PresentationLayer
```

The default connection string is in `PresentationLayer/appsettings.json`. Override it with:

```bash
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=labsafety;Username=postgres;Password=postgres"
```

The application applies migrations and seeds synthetic data on startup when the database is
reachable.

## Docker

```bash
./docker/compose.sh up -d --build
curl http://localhost:8080/health
./docker/compose.sh down
```

## Database

EF Core migrations live in `DataAccessLayer/Migrations`. Add a migration with:

```bash
dotnet ef migrations add <Name> -p DataAccessLayer -s PresentationLayer
```

Apply migrations with:

```bash
dotnet ef database update -p DataAccessLayer -s PresentationLayer
```

## Tests

Unit tests live in `Testing`. Run them with:

```bash
dotnet test LabSafety.sln
```

Coverage is collected by Coverlet during CI.
