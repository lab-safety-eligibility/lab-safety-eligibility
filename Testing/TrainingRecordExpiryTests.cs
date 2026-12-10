using Shared.Entities;

namespace Testing;

public class TrainingRecordExpiryTests
{
    [Fact]
    public void Create_DerivesExpiryFromValidityPeriod()
    {
        var personId = Guid.NewGuid();
        var trainingType = new TrainingType
        {
            Id = Guid.NewGuid(),
            Name = "Lab Safety Basics",
            ValidityMonths = 12
        };
        var completedOn = new DateOnly(2026, 12, 10);

        var record = TrainingRecord.Create(personId, trainingType, completedOn);

        Assert.Equal(personId, record.PersonId);
        Assert.Equal(trainingType.Id, record.TrainingTypeId);
        Assert.Equal(completedOn, record.CompletedOn);
        Assert.Equal(completedOn.AddMonths(12), record.ExpiresOn);
    }
}
