using SharedLibrary.Enums;

namespace SharedLibrary.Entities;

public class Person
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public PersonRole Role { get; set; }
    public ICollection<TrainingRecord> TrainingRecords { get; set; } = new List<TrainingRecord>();
}
