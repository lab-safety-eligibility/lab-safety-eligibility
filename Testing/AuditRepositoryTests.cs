using DataAccess.Repositories;
using Shared.Entities;

namespace Testing;

public class AuditRepositoryTests
{
    [Fact]
    public async Task AddAsync_SavesAndListRecentAsyncReturnsNewestFirst()
    {
        await using var testDb = await PostgresTestDb.CreateAsync();
        var repository = new AuditRepository(testDb.Db);

        await repository.AddAsync(new AuditEntry
        {
            Actor = "Beşir",
            Action = "Seed",
            EntityType = "Database",
            EntityId = "one",
            CreatedAt = new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero)
        });
        await repository.AddAsync(new AuditEntry
        {
            Actor = "Esat",
            Action = "Approve",
            EntityType = "AccessException",
            EntityId = "two",
            CreatedAt = new DateTimeOffset(2026, 12, 22, 9, 0, 0, TimeSpan.Zero)
        });

        var recent = await repository.ListRecentAsync(2);

        Assert.Equal(new[] { "Esat", "Beşir" }, recent.Select(x => x.Actor));
        Assert.Equal(2, recent.Count);
    }
}
