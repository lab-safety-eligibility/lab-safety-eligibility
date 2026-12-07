namespace SharedLibrary.Entities;

public class TrainingRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public Guid TrainingTypeId { get; set; }
    public TrainingType TrainingType { get; set; } = null!;
    public DateOnly CompletedOn { get; set; }
    public DateOnly ExpiresOn { get; set; }
}
