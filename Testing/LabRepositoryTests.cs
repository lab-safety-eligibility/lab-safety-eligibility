using DataAccess.Repositories;
using Shared.Entities;

namespace Testing;

public class LabRepositoryTests
{
    [Fact]
    public async Task GetByIdAsync_IncludesCategoryRequirements_AndListOrdersByName()
    {
        await using var testDb = await PostgresTestDb.CreateAsync();
        var safety = new TrainingType { Name = "Lab Safety Basics", ValidityMonths = 12 };
        var general = new LabCategory
        {
            Name = "General Labs",
            RequiredTrainings = new List<LabCategoryTrainingRequirement>
            {
                new() { TrainingType = safety }
            }
        };
        var chemistry = new LabCategory { Name = "Chemistry Labs" };
        var alpha = new Lab { Name = "Alpha Lab", LabCategory = general };
        var beta = new Lab { Name = "Beta Lab", LabCategory = chemistry };

        testDb.Db.AddRange(safety, general, chemistry, alpha, beta);
        await testDb.Db.SaveChangesAsync();

        var repository = new LabRepository(testDb.Db);
        var byId = await repository.GetByIdAsync(alpha.Id);
        var list = await repository.ListAsync();

        Assert.NotNull(byId);
        Assert.Equal("General Labs", byId.LabCategory.Name);
        Assert.Contains(byId.LabCategory.RequiredTrainings, x => x.TrainingType.Name == "Lab Safety Basics");
        Assert.Equal(new[] { "Alpha Lab", "Beta Lab" }, list.Select(x => x.Name));
        Assert.Equal("General Labs", list[0].LabCategory.Name);
    }
}
