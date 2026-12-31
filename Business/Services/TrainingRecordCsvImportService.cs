using System.Globalization;
using Shared.Entities;

namespace Business.Services;

public record TrainingRecordImportError(int Line, string Message);

public class TrainingRecordImportResult
{
    public IReadOnlyList<TrainingRecord> Records { get; init; } = Array.Empty<TrainingRecord>();
    public IReadOnlyList<TrainingRecordImportError> Errors { get; init; } = Array.Empty<TrainingRecordImportError>();
    public int ImportedCount => Records.Count;
}

public class TrainingRecordCsvImportService
{
    public TrainingRecordImportResult Parse(
        string csv,
        IReadOnlyDictionary<string, Person> personsByEmail,
        IReadOnlyDictionary<string, TrainingType> trainingTypesByName)
    {
        var records = new List<TrainingRecord>();
        var errors = new List<TrainingRecordImportError>();
        var lines = (csv ?? string.Empty)
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n');

        var header = lines.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim();
        if (!string.Equals(header, "PersonEmail,TrainingType,CompletedOn", StringComparison.OrdinalIgnoreCase))
        {
            return new TrainingRecordImportResult
            {
                Errors = new[] { new TrainingRecordImportError(1, "Expected header PersonEmail,TrainingType,CompletedOn.") }
            };
        }

        var headerSeen = false;
        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index].Trim();
            if (line.Length == 0)
            {
                continue;
            }

            if (!headerSeen)
            {
                headerSeen = true;
                continue;
            }

            var lineNumber = index + 1;
            var parts = line.Split(',');
            if (parts.Length != 3)
            {
                errors.Add(new TrainingRecordImportError(lineNumber, "Expected three columns."));
                continue;
            }

            var email = parts[0].Trim();
            var trainingTypeName = parts[1].Trim();
            var completedText = parts[2].Trim();

            if (!personsByEmail.TryGetValue(email, out var person))
            {
                errors.Add(new TrainingRecordImportError(lineNumber, $"Person not found: {email}."));
                continue;
            }

            if (!trainingTypesByName.TryGetValue(trainingTypeName, out var trainingType))
            {
                errors.Add(new TrainingRecordImportError(lineNumber, $"Training type not found: {trainingTypeName}."));
                continue;
            }

            if (!DateOnly.TryParseExact(
                completedText,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var completedOn))
            {
                errors.Add(new TrainingRecordImportError(lineNumber, $"Invalid date: {completedText}."));
                continue;
            }

            try
            {
                records.Add(TrainingRecord.Create(person.Id, trainingType, completedOn));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                errors.Add(new TrainingRecordImportError(lineNumber, ex.Message));
            }
        }

        return new TrainingRecordImportResult { Records = records, Errors = errors };
    }
}
