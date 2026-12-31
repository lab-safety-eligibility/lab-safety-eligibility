using Business.Services;
using Shared.Entities;

namespace Testing;

public class TrainingRecordCsvImportServiceTests
{
    private static (Person Person, TrainingType Type, Dictionary<string, Person> Persons, Dictionary<string, TrainingType> Types) BuildData()
    {
        var person = new Person { FullName = "Ayşe Yılmaz", Email = "ayse@example.test" };
        var type = new TrainingType { Name = "Lab Safety Basics", ValidityMonths = 12 };

        return (
            person,
            type,
            new Dictionary<string, Person>(StringComparer.OrdinalIgnoreCase) { [person.Email] = person },
            new Dictionary<string, TrainingType>(StringComparer.OrdinalIgnoreCase) { [type.Name] = type });
    }

    [Fact]
    public void Parse_ImportsValidRows()
    {
        var data = BuildData();
        var service = new TrainingRecordCsvImportService();

        var result = service.Parse(
            "PersonEmail,TrainingType,CompletedOn\nayse@example.test,Lab Safety Basics,2026-12-01\n",
            data.Persons,
            data.Types);

        var record = Assert.Single(result.Records);
        Assert.Empty(result.Errors);
        Assert.Equal(data.Person.Id, record.PersonId);
        Assert.Equal(new DateOnly(2027, 12, 1), record.ExpiresOn);
    }

    [Fact]
    public void Parse_ReportsMissingPersonAndInvalidDate()
    {
        var data = BuildData();
        var service = new TrainingRecordCsvImportService();

        var result = service.Parse(
            "PersonEmail,TrainingType,CompletedOn\nmissing@example.test,Lab Safety Basics,2026-12-01\nayse@example.test,Lab Safety Basics,not-a-date\n",
            data.Persons,
            data.Types);

        Assert.Empty(result.Records);
        Assert.Equal(2, result.Errors.Count);
        Assert.Contains(result.Errors, x => x.Line == 2 && x.Message.Contains("Person not found"));
        Assert.Contains(result.Errors, x => x.Line == 3 && x.Message.Contains("Invalid date"));
    }

    [Fact]
    public void Parse_RejectsAnInvalidHeader()
    {
        var data = BuildData();
        var service = new TrainingRecordCsvImportService();

        var result = service.Parse("Email,Training,Date\n", data.Persons, data.Types);

        Assert.Empty(result.Records);
        Assert.Single(result.Errors);
        Assert.Contains("header", result.Errors[0].Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_SkipsBlankLines()
    {
        var data = BuildData();
        var service = new TrainingRecordCsvImportService();

        var result = service.Parse(
            "PersonEmail,TrainingType,CompletedOn\n\nayse@example.test,Lab Safety Basics,2026-12-01\n\n",
            data.Persons,
            data.Types);

        Assert.Single(result.Records);
        Assert.Empty(result.Errors);
    }
}
