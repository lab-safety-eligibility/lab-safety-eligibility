namespace SharedLibrary.Entities;

public class LabCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public ICollection<Lab> Labs { get; set; } = new List<Lab>();
    public ICollection<LabCategoryTrainingRequirement> RequiredTrainings { get; set; } = new List<LabCategoryTrainingRequirement>();
}
