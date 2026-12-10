using Business.Services;
using Moq;
using Shared.Entities;
using Shared.Repositories;

namespace Testing;

public class LabCategoryServiceTests
{
    [Fact]
    public async Task GetRequirementsAsync_ReturnsRequiredTrainingTypes()
    {
        var categoryId = Guid.NewGuid();
        var trainingTypeId = Guid.NewGuid();
        var category = new LabCategory
        {
            Id = categoryId,
            Name = "General Labs",
            RequiredTrainings = new List<LabCategoryTrainingRequirement>
            {
                new()
                {
                    LabCategoryId = categoryId,
                    TrainingTypeId = trainingTypeId,
                    TrainingType = new TrainingType
                    {
                        Id = trainingTypeId,
                        Name = "Lab Safety Basics",
                        ValidityMonths = 12
                    }
                }
            }
        };

        var categories = new Mock<ILabCategoryRepository>();
        categories
            .Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        var service = new LabCategoryService(categories.Object);
        var result = await service.GetRequirementsAsync(categoryId);

        var requirement = Assert.Single(result);
        Assert.Equal(trainingTypeId, requirement.TrainingTypeId);
        Assert.Equal("Lab Safety Basics", requirement.TrainingType.Name);
    }
}
