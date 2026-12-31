using System.Diagnostics;
using Business.Services;
using Shared.Entities;

namespace Testing;

public class PerformanceBaselineTests
{
    [Fact]
    public void Check_WithOneThousandRecords_CompletesUnderOneHundredMilliseconds()
    {
        var service = new EligibilityService();
        var required = Enumerable.Range(0, 10).Select(_ => Guid.NewGuid()).ToArray();
        var records = Enumerable.Range(0, 1000)
            .Select(index => new TrainingRecord
            {
                TrainingTypeId = required[index % required.Length],
                ExpiresOn = new DateOnly(2027, 1, 1)
            })
            .ToList();

        var stopwatch = Stopwatch.StartNew();
        var result = service.Check(records, required, new DateOnly(2026, 12, 31));
        stopwatch.Stop();

        Assert.True(result.IsEligible);
        Assert.True(
            stopwatch.ElapsedMilliseconds < 100,
            $"Eligibility check took {stopwatch.ElapsedMilliseconds} ms.");
    }
}
