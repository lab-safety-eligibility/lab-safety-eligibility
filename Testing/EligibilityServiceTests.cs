using BusinessLayer.Services;
using SharedLibrary.Entities;

namespace Testing;

public class EligibilityServiceTests
{
    private readonly EligibilityService _service = new();

    [Fact]
    public void IsEligible_WhenAllRequiredTrainingsAreValid()
    {
        var labSafetyId = Guid.NewGuid();
        var wasteId = Guid.NewGuid();
        var checkDate = new DateOnly(2026, 12, 10);

        var records = new[]
        {
            new TrainingRecord
            {
                TrainingTypeId = labSafetyId,
                CompletedOn = checkDate.AddMonths(-2),
                ExpiresOn = checkDate.AddMonths(10)
            },
            new TrainingRecord
            {
                TrainingTypeId = wasteId,
                CompletedOn = checkDate.AddMonths(-1),
                ExpiresOn = checkDate.AddMonths(11)
            }
        };

        var result = _service.Check(records, new[] { labSafetyId, wasteId }, checkDate);

        Assert.True(result.IsEligible);
        Assert.Empty(result.MissingTrainingTypeIds);
        Assert.Empty(result.ExpiredTrainingTypeIds);
    }

    [Fact]
    public void IsNotEligible_WhenARequiredTrainingIsMissing()
    {
        var labSafetyId = Guid.NewGuid();
        var wasteId = Guid.NewGuid();
        var checkDate = new DateOnly(2026, 12, 10);

        var records = new[]
        {
            new TrainingRecord
            {
                TrainingTypeId = labSafetyId,
                CompletedOn = checkDate.AddMonths(-2),
                ExpiresOn = checkDate.AddMonths(10)
            }
        };

        var result = _service.Check(records, new[] { labSafetyId, wasteId }, checkDate);

        Assert.False(result.IsEligible);
        Assert.Contains(wasteId, result.MissingTrainingTypeIds);
    }

    [Fact]
    public void IsNotEligible_WhenARequiredTrainingIsExpired()
    {
        var labSafetyId = Guid.NewGuid();
        var checkDate = new DateOnly(2026, 12, 10);

        var records = new[]
        {
            new TrainingRecord
            {
                TrainingTypeId = labSafetyId,
                CompletedOn = checkDate.AddMonths(-14),
                ExpiresOn = checkDate.AddDays(-1)
            }
        };

        var result = _service.Check(records, new[] { labSafetyId }, checkDate);

        Assert.False(result.IsEligible);
        Assert.Contains(labSafetyId, result.ExpiredTrainingTypeIds);
    }

    [Fact]
    public void IsEligible_WhenTrainingExpiresOnTheCheckDate()
    {
        var labSafetyId = Guid.NewGuid();
        var checkDate = new DateOnly(2026, 12, 10);

        var records = new[]
        {
            new TrainingRecord
            {
                TrainingTypeId = labSafetyId,
                CompletedOn = checkDate.AddMonths(-12),
                ExpiresOn = checkDate
            }
        };

        var result = _service.Check(records, new[] { labSafetyId }, checkDate);

        Assert.True(result.IsEligible);
    }
}
