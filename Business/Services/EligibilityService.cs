using Shared.Entities;
using Shared.Repositories;

namespace Business.Services;

public class EligibilityService : IEligibilityService
{
    private readonly ITrainingRecordRepository? _trainingRecords;
    private readonly ILabRepository? _labs;

    public EligibilityService()
    {
    }

    public EligibilityService(ITrainingRecordRepository trainingRecords, ILabRepository labs)
    {
        _trainingRecords = trainingRecords;
        _labs = labs;
    }

    public EligibilityResult Check(
        IEnumerable<TrainingRecord> records,
        IEnumerable<Guid> requiredTrainingTypeIds,
        DateOnly checkDate)
    {
        var required = requiredTrainingTypeIds.Distinct().ToList();
        var recordList = records.ToList();

        var validTrainingTypeIds = recordList
            .Where(x => x.ExpiresOn >= checkDate)
            .Select(x => x.TrainingTypeId)
            .ToHashSet();

        var missing = required
            .Where(id => recordList.All(record => record.TrainingTypeId != id))
            .ToList();

        var expired = required
            .Where(id => recordList.Any(record => record.TrainingTypeId == id) && !validTrainingTypeIds.Contains(id))
            .ToList();

        return new EligibilityResult(
            IsEligible: missing.Count == 0 && expired.Count == 0,
            MissingTrainingTypeIds: missing,
            ExpiredTrainingTypeIds: expired);
    }

    public async Task<EligibilityResult> CheckForLabAsync(
        Guid personId,
        Guid labId,
        DateOnly checkDate,
        CancellationToken cancellationToken = default)
    {
        if (_trainingRecords is null || _labs is null)
        {
            throw new InvalidOperationException("Lab eligibility checks require repositories.");
        }

        var lab = await _labs.GetByIdAsync(labId, cancellationToken)
            ?? throw new InvalidOperationException($"Lab {labId} was not found.");

        var requiredTrainingTypeIds = lab.LabCategory.RequiredTrainings
            .Select(x => x.TrainingTypeId);

        var records = await _trainingRecords.ListForPersonAsync(personId, cancellationToken);

        return Check(records, requiredTrainingTypeIds, checkDate);
    }
}
