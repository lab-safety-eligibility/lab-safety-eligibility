using Shared.Entities;
using Shared.Repositories;

namespace Business.Services;

public class TrainingExpiryService
{
    private readonly ITrainingRecordRepository _records;

    public TrainingExpiryService(ITrainingRecordRepository records)
    {
        _records = records;
    }

    public async Task<IReadOnlyList<TrainingRecord>> ListExpiringSoonAsync(
        Guid personId,
        DateOnly asOf,
        int days = 30,
        CancellationToken cancellationToken = default)
    {
        if (days < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(days), "The window must not be negative.");
        }

        var records = await _records.ListForPersonAsync(personId, cancellationToken);
        var end = asOf.AddDays(days);

        return records
            .Where(x => x.ExpiresOn >= asOf && x.ExpiresOn <= end)
            .OrderBy(x => x.ExpiresOn)
            .ToList();
    }
}
