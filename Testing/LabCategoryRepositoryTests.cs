using DataAccess.Repositories;
using Shared.Entities;

namespace Testing;

public class LabCategoryRepositoryTests
{
    [Fact]
    public async Task GetByIdAndList_IncludeRequirementsAndTrainingTypes()
    {
        await using var testDb = await PostgresTestDb.CreateAsync();
        var safety = new TrainingType { Name = "Lab Safety Basics", ValidityMonths = 12 };
        var waste = new TrainingType { Name = "Chemical Waste Management", ValidityMonths = 12 };
        var chemistry = new LabCategory
        {
            Name = "Chemistry Labs",
            RequiredTrainings = new List<LabCategoryTrainingRequirement>
            {
                new() { TrainingType = safety },
                new() { TrainingType = waste }
            }
        };
        var biology = new LabCategory { Name = "Biology Labs" };

        testDb.Db.AddRange(safety, waste, chemistry, biology);
        await testDb.Db.SaveChangesAsync();

        var repository = new LabCategoryRepository(testDb.Db);
        var byId = await repository.GetByIdAsync(chemistry.Id);
        var list = await repository.ListAsync();

        Assert.NotNull(byId);
        Assert.Equal(2, byId.RequiredTrainings.Count);
        Assert.Contains(byId.RequiredTrainings, x => x.TrainingType.Name == "Chemical Waste Management");
        Assert.Equal(new[] { "Biology Labs", "Chemistry Labs" }, list.Select(x => x.Name));
        Assert.Equal(2, list[1].RequiredTrainings.Count);
    }
}
