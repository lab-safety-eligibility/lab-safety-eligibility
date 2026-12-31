using Business.Services;
using Shared.Entities;

namespace Presentation.Models;

public class EligibilityViewModel
{
    public IReadOnlyList<Person> Persons { get; init; } = Array.Empty<Person>();
    public IReadOnlyList<Lab> Labs { get; init; } = Array.Empty<Lab>();
    public Guid? PersonId { get; init; }
    public Guid? LabId { get; init; }
    public DateOnly CheckDate { get; init; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public string? PersonName { get; init; }
    public string? LabName { get; init; }
    public EligibilityResult? Result { get; init; }
    public IReadOnlyList<string> MissingTrainingNames { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> ExpiredTrainingNames { get; init; } = Array.Empty<string>();
}
