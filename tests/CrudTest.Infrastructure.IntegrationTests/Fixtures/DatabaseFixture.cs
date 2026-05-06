using CrudTest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CrudTest.Infrastructure.IntegrationTests.Fixtures;

/// <summary>
/// Shared test fixture that opens a real connection to the SQL Server instance running
/// in Docker (port 1432). A single DbContext is reused across all tests in the same
/// test class to avoid the cost of creating a new connection per test.
///
/// PREREQUISITE: docker compose up -d must be running before executing integration tests.
/// The database must have been initialized by docker/sql/01-init.sql.
/// </summary>
public sealed class DatabaseFixture : IDisposable
{
    public CatalogDbContext DbContext { get; }

    public DatabaseFixture()
    {
        // Load connection string from the dedicated integration test settings file.
        // Environment variables override file values, which allows CI to inject
        // a different connection string without modifying the file.
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.IntegrationTests.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        DbContext = new CatalogDbContext(options);
    }

    public void Dispose() => DbContext.Dispose();
}
