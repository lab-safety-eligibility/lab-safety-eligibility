using Business.Services;
using Moq;
using Shared.Entities;
using Shared.Repositories;

namespace Testing;

public class TrainingRecordQueryServiceTests
{
    [Fact]
    public async Task SearchAsync_FiltersByTrainingTypeAndPaginates()
    {
        var personId = Guid.NewGuid();
        var labSafetyId = Guid.NewGuid();
        var wasteId = Guid.NewGuid();

        var records = new List<TrainingRecord>
        {
            new() { TrainingTypeId = labSafetyId, ExpiresOn = new DateOnly(2026, 12, 30) },
            new() { TrainingTypeId = labSafetyId, ExpiresOn = new DateOnly(2027, 1, 15) },
            new() { TrainingTypeId = labSafetyId, ExpiresOn = new DateOnly(2027, 2, 1) },
            new() { TrainingTypeId = wasteId, ExpiresOn = new DateOnly(2027, 1, 20) }
        };

        var repository = new Mock<ITrainingRecordRepository>();
        repository
            .Setup(x => x.ListForPersonAsync(personId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(records);

        var service = new TrainingRecordQueryService(repository.Object);

        var result = await service.SearchAsync(personId, labSafetyId, page: 1, pageSize: 2);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(3, result.TotalCount);
        Assert.All(result.Items, item => Assert.Equal(labSafetyId, item.TrainingTypeId));
    }
}
