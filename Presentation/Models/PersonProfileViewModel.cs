using Business.Services;
using Shared.Entities;

namespace Presentation.Models;

public record PersonLabEligibilityRow(Lab Lab, EligibilityResult Result);

public class PersonProfileViewModel
{
    public Person Person { get; init; } = null!;
    public IReadOnlyList<TrainingRecord> Trainings { get; init; } = Array.Empty<TrainingRecord>();
    public IReadOnlyList<AccessException> Exceptions { get; init; } = Array.Empty<AccessException>();
    public IReadOnlyList<PersonLabEligibilityRow> LabEligibility { get; init; } = Array.Empty<PersonLabEligibilityRow>();
    public DateOnly AsOf { get; init; } = DateOnly.FromDateTime(DateTime.UtcNow);
}
