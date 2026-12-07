namespace BusinessLayer.Services;

public record EligibilityResult(
    bool IsEligible,
    IReadOnlyList<Guid> MissingTrainingTypeIds,
    IReadOnlyList<Guid> ExpiredTrainingTypeIds);
