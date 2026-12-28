using Business.Services;
using Shared.Entities;

namespace Presentation.Models;

public class TrainingRecordsViewModel
{
    public IReadOnlyList<Person> Persons { get; init; } = Array.Empty<Person>();
    public Guid? PersonId { get; init; }
    public Guid? TrainingTypeId { get; init; }
    public IReadOnlyList<TrainingType> TrainingTypes { get; init; } = Array.Empty<TrainingType>();
    public PagedResult<TrainingRecord> Records { get; init; } = new(Array.Empty<TrainingRecord>(), 0, 1, 10);
}
