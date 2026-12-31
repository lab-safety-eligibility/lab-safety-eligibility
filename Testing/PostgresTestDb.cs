using DataAccess;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Testing;

public sealed class PostgresTestDb : IAsyncDisposable
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static PostgreSqlContainer? _container;

    private PostgresTestDb(LabSafetyDbContext db)
    {
        Db = db;
    }

    public LabSafetyDbContext Db { get; }

    public static async Task<string> GetConnectionStringAsync()
    {
        await Gate.WaitAsync();
        try
        {
            if (_container is null)
            {
                _container = new PostgreSqlBuilder()
                    .WithImage("postgres:16-alpine")
                    .Build();
                await _container.StartAsync();
            }

            return _container.GetConnectionString();
        }
        finally
        {
            Gate.Release();
        }
    }

    public static async Task ResetAsync()
    {
        var connectionString = await GetConnectionStringAsync();
        var options = new DbContextOptionsBuilder<LabSafetyDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var db = new LabSafetyDbContext(options);
        await db.Database.EnsureCreatedAsync();
        await db.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE \"NotificationReads\", \"TrainingRecords\", \"LabCategoryTrainingRequirements\", \"AccessExceptions\", \"AuditEntries\", \"Labs\", \"LabCategories\", \"TrainingTypes\", \"Persons\" CASCADE");
    }

    public static async Task<PostgresTestDb> CreateAsync()
    {
        await ResetAsync();
        var connectionString = await GetConnectionStringAsync();
        var options = new DbContextOptionsBuilder<LabSafetyDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new PostgresTestDb(new LabSafetyDbContext(options));
    }

    public ValueTask DisposeAsync()
    {
        return Db.DisposeAsync();
    }
}
