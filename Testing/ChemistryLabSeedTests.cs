using DataAccess;
using DataAccess.Seed;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Testing;

[Trait("Category", "Integration")]
public class ChemistryLabSeedTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    [Fact]
    public async Task SeedAsync_RestoresChemicalWasteRequirementForExistingData()
    {
        var options = new DbContextOptionsBuilder<LabSafetyDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .Options;

        await using (var db = new LabSafetyDbContext(options))
        {
            await db.Database.MigrateAsync();
            await DbSeeder.SeedAsync(db);

            var chemistry = await db.LabCategories
                .Include(x => x.RequiredTrainings)
                .ThenInclude(x => x.TrainingType)
                .SingleAsync(x => x.Name == "Chemistry Labs");

            var requirement = chemistry.RequiredTrainings
                .Single(x => x.TrainingType.Name == "Chemical Waste Management");

            db.LabCategoryTrainingRequirements.Remove(requirement);
            await db.SaveChangesAsync();

            db.ChangeTracker.Clear();
            await DbSeeder.SeedAsync(db);
        }

        await using var verify = new LabSafetyDbContext(options);
        var refreshed = await verify.LabCategories
            .Include(x => x.RequiredTrainings)
            .ThenInclude(x => x.TrainingType)
            .SingleAsync(x => x.Name == "Chemistry Labs");

        Assert.Contains(refreshed.RequiredTrainings, x => x.TrainingType.Name == "Chemical Waste Management");
    }
}
