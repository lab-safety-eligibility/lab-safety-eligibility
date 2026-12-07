namespace SharedLibrary.Entities;

public class TrainingType
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int ValidityMonths { get; set; }
    public ICollection<TrainingRecord> Records { get; set; } = new List<TrainingRecord>();
    public ICollection<LabCategoryTrainingRequirement> CategoryRequirements { get; set; } = new List<LabCategoryTrainingRequirement>();
}
