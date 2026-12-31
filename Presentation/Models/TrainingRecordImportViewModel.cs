using Business.Services;

namespace Presentation.Models;

public class TrainingRecordImportViewModel
{
    public int ImportedCount { get; init; }
    public IReadOnlyList<TrainingRecordImportError> Errors { get; init; } = Array.Empty<TrainingRecordImportError>();
}
