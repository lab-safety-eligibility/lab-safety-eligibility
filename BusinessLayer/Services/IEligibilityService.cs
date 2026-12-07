using SharedLibrary.Entities;

namespace BusinessLayer.Services;

public interface IEligibilityService
{
    EligibilityResult Check(
        IEnumerable<TrainingRecord> records,
        IEnumerable<Guid> requiredTrainingTypeIds,
        DateOnly checkDate);
}
