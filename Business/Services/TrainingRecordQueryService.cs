using Shared.Entities;
using Shared.Repositories;

namespace Business.Services;

public class TrainingRecordQueryService
{
    private readonly ITrainingRecordRepository _records;

    public TrainingRecordQueryService(ITrainingRecordRepository records)
    {
        _records = records;
    }

    public async Task<PagedResult<TrainingRecord>> SearchAsync(
        Guid personId,
        Guid? trainingTypeId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            page = 1;
        }

        if (pageSize < 1)
        {
            pageSize = 20;
        }

        var records = await _records.ListForPersonAsync(personId, cancellationToken);
        var filtered = trainingTypeId is null
            ? records.ToList()
            : records.Where(x => x.TrainingTypeId == trainingTypeId).ToList();

        var total = filtered.Count;
        var items = filtered
            .OrderBy(x => x.ExpiresOn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<TrainingRecord>(items, total, page, pageSize);
    }
}
