# CrudTest - .NET 10 Web API for Testing

## Stack
- .NET 10 Web API
- SQL Server (Docker Compose)
- EF Core 10 (database-first style)
- xUnit + Moq + FluentAssertions

## Project structure
- src/CrudTest.Api
- src/CrudTest.Application
- src/CrudTest.Infrastructure
- tests/CrudTest.Application.UnitTests
- tests/CrudTest.Api.HttpTests

## Run database
1. `docker compose up -d`
2. The init container applies `docker/sql/01-init.sql`.
3. SQL Server host port: `1432`.

To reinitialize the database from scratch (re-run the SQL init script without restarting SQL Server):
```
docker compose up sqlserver-init --force-recreate
```

## Run API
1. `dotnet run --project src/CrudTest.Api/CrudTest.Api.csproj`
2. Test endpoint: `GET /api/products?pageNumber=1&pageSize=10`

## Run tests
- `dotnet test CrudTest.slnx`

## Test strategy in this sample
- `CrudTest.Application.UnitTests`: unit tests for business logic with mocked repository. **No database required.**
- `CrudTest.Api.HttpTests`: HTTP tests that call real API endpoints through `WebApplicationFactory`, with a fake service injected. **No database required.**
- `CrudTest.Infrastructure.IntegrationTests`: integration tests that run real SQL queries via EF Core against SQL Server. **Docker must be running.** Tests are tagged `[Trait("Category","Integration")]` so they can be excluded in CI without Docker:
  ```
  dotnet test --filter "Category!=Integration"
  ```

## Regenerate EF entities from DB (database-first)
- `pwsh ./scripts/scaffold-db.ps1`

## Notes
- The current NuGet advisory warns about `System.Security.Cryptography.Xml`. Keep dependencies monitored and update when the advisory is resolved upstream.
