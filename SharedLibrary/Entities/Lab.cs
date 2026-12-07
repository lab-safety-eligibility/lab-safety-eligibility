namespace SharedLibrary.Entities;

public class Lab
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public Guid LabCategoryId { get; set; }
    public LabCategory LabCategory { get; set; } = null!;
}
