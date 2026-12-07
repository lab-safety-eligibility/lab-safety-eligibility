using SharedLibrary.Entities;

namespace BusinessLayer.Services;

public class EligibilityService : IEligibilityService
{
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
}
