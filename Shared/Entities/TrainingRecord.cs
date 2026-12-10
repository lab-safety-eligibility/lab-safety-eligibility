namespace Shared.Entities;

public class TrainingRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public Guid TrainingTypeId { get; set; }
    public TrainingType TrainingType { get; set; } = null!;
    public DateOnly CompletedOn { get; set; }
    public DateOnly ExpiresOn { get; set; }

    public static TrainingRecord Create(Guid personId, TrainingType trainingType, DateOnly completedOn)
    {
        ArgumentNullException.ThrowIfNull(trainingType);

        if (trainingType.ValidityMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(trainingType), "Validity period must be positive.");
        }

        return new TrainingRecord
        {
            PersonId = personId,
            TrainingTypeId = trainingType.Id,
            TrainingType = trainingType,
            CompletedOn = completedOn,
            ExpiresOn = completedOn.AddMonths(trainingType.ValidityMonths)
        };
    }
}
