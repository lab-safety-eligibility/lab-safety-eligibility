using Shared.Entities;

namespace Business.Services;

public interface IEligibilityService
{
    EligibilityResult Check(
        IEnumerable<TrainingRecord> records,
        IEnumerable<Guid> requiredTrainingTypeIds,
        DateOnly checkDate);
}
