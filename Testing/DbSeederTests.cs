using DataAccess.Seed;
using Microsoft.EntityFrameworkCore;

namespace Testing;

public class DbSeederTests
{
    [Fact]
    public async Task SeedAsync_CreatesReferenceDataAndIsIdempotent()
    {
        await using var testDb = await PostgresTestDb.CreateAsync();

        await DbSeeder.SeedAsync(testDb.Db);

        Assert.Equal(4, await testDb.Db.Persons.CountAsync());
        Assert.Equal(4, await testDb.Db.TrainingTypes.CountAsync());
        Assert.Equal(3, await testDb.Db.LabCategories.CountAsync());
        Assert.Equal(3, await testDb.Db.Labs.CountAsync());
        Assert.Equal(8, await testDb.Db.TrainingRecords.CountAsync());
        Assert.Equal(1, await testDb.Db.AuditEntries.CountAsync());

        await DbSeeder.SeedAsync(testDb.Db);

        Assert.Equal(4, await testDb.Db.Persons.CountAsync());
        Assert.Equal(8, await testDb.Db.TrainingRecords.CountAsync());
        Assert.Equal(1, await testDb.Db.AuditEntries.CountAsync());
    }

    [Fact]
    public async Task SeedAsync_RestoresChemistryRequirement()
    {
        await using var testDb = await PostgresTestDb.CreateAsync();
        await DbSeeder.SeedAsync(testDb.Db);

        var chemistry = await testDb.Db.LabCategories
            .Include(x => x.RequiredTrainings)
            .ThenInclude(x => x.TrainingType)
            .SingleAsync(x => x.Name == "Chemistry Labs");
        var requirement = chemistry.RequiredTrainings
            .Single(x => x.TrainingType.Name == "Chemical Waste Management");
        testDb.Db.LabCategoryTrainingRequirements.Remove(requirement);
        await testDb.Db.SaveChangesAsync();

        await DbSeeder.SeedAsync(testDb.Db);

        testDb.Db.ChangeTracker.Clear();
        var refreshed = await testDb.Db.LabCategories
            .Include(x => x.RequiredTrainings)
            .ThenInclude(x => x.TrainingType)
            .SingleAsync(x => x.Name == "Chemistry Labs");

        Assert.Contains(refreshed.RequiredTrainings, x => x.TrainingType.Name == "Chemical Waste Management");
        Assert.Equal(2, refreshed.RequiredTrainings.Count);
    }
}
