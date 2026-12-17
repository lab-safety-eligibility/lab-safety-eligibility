using Business.Services;
using Moq;
using Shared.Entities;
using Shared.Repositories;

namespace Testing;

public class TrainingExpiryServiceTests
{
    [Fact]
    public async Task ListExpiringSoonAsync_ReturnsRecordsInsideWindow()
    {
        var personId = Guid.NewGuid();
        var asOf = new DateOnly(2026, 12, 14);

        var inside = new TrainingRecord
        {
            TrainingTypeId = Guid.NewGuid(),
            ExpiresOn = asOf.AddDays(10)
        };
        var outside = new TrainingRecord
        {
            TrainingTypeId = Guid.NewGuid(),
            ExpiresOn = asOf.AddDays(45)
        };
        var expired = new TrainingRecord
        {
            TrainingTypeId = Guid.NewGuid(),
            ExpiresOn = asOf.AddDays(-1)
        };

        var records = new Mock<ITrainingRecordRepository>();
        records
            .Setup(x => x.ListForPersonAsync(personId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TrainingRecord> { inside, outside, expired });

        var service = new TrainingExpiryService(records.Object);
        var result = await service.ListExpiringSoonAsync(personId, asOf);

        var record = Assert.Single(result);
        Assert.Same(inside, record);
    }
}
