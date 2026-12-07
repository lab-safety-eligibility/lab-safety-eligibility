namespace SharedLibrary.Entities;

public class LabCategoryTrainingRequirement
{
    public Guid LabCategoryId { get; set; }
    public LabCategory LabCategory { get; set; } = null!;
    public Guid TrainingTypeId { get; set; }
    public TrainingType TrainingType { get; set; } = null!;
}
