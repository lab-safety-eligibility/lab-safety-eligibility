using BusinessLayer.Services;
using Moq;
using SharedLibrary.Entities;
using SharedLibrary.Repositories;

namespace Testing;

public class EligibilityServiceLabTests
{
    [Fact]
    public async Task CheckForLabAsync_ReturnsEligible_WhenAllRequiredTrainingsAreValid()
    {
        var personId = Guid.NewGuid();
        var labId = Guid.NewGuid();
        var trainingTypeId = Guid.NewGuid();
        var checkDate = new DateOnly(2026, 12, 10);

        var trainingType = new TrainingType
        {
            Id = trainingTypeId,
            Name = "Lab Safety Basics",
            ValidityMonths = 12
        };

        var category = new LabCategory
        {
            Id = Guid.NewGuid(),
            Name = "General Labs",
            RequiredTrainings = new List<LabCategoryTrainingRequirement>
            {
                new()
                {
                    TrainingTypeId = trainingTypeId,
                    TrainingType = trainingType
                }
            }
        };

        var lab = new Lab
        {
            Id = labId,
            Name = "General Lab A",
            LabCategoryId = category.Id,
            LabCategory = category
        };

        var record = new TrainingRecord
        {
            PersonId = personId,
            TrainingTypeId = trainingTypeId,
            TrainingType = trainingType,
            CompletedOn = checkDate.AddMonths(-2),
            ExpiresOn = checkDate.AddMonths(10)
        };

        var records = new Mock<ITrainingRecordRepository>();
        records
            .Setup(x => x.ListForPersonAsync(personId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TrainingRecord> { record });

        var labs = new Mock<ILabRepository>();
        labs
            .Setup(x => x.GetByIdAsync(labId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lab);

        var service = new EligibilityService(records.Object, labs.Object);
        var result = await service.CheckForLabAsync(personId, labId, checkDate);

        Assert.True(result.IsEligible);
    }
}
