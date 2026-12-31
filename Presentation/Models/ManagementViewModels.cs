using System.ComponentModel.DataAnnotations;
using Shared.Entities;
using Shared.Enums;

namespace Presentation.Models;

public class PersonFormViewModel
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(160)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    public PersonRole Role { get; set; } = PersonRole.Student;
}

public class TrainingTypeFormViewModel
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(160)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 120)]
    public int ValidityMonths { get; set; } = 12;
}

public class LabCategoryFormViewModel
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(160)]
    public string Name { get; set; } = string.Empty;

    public List<Guid> RequiredTrainingTypeIds { get; set; } = new();

    public IReadOnlyList<TrainingType> TrainingTypes { get; set; } = Array.Empty<TrainingType>();
}

public class LabFormViewModel
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public Guid LabCategoryId { get; set; }

    public IReadOnlyList<LabCategory> LabCategories { get; set; } = Array.Empty<LabCategory>();
}
