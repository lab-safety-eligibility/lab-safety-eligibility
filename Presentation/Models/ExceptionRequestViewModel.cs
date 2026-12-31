using System.ComponentModel.DataAnnotations;
using Shared.Entities;

namespace Presentation.Models;

public class ExceptionRequestViewModel
{
    [Required]
    public Guid PersonId { get; set; }

    [Required]
    public Guid LabCategoryId { get; set; }

    [Required]
    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;

    [Required]
    public DateOnly StartsOn { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    [Required]
    public DateOnly EndsOn { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(7);

    public IReadOnlyList<Person> Persons { get; init; } = Array.Empty<Person>();
    public IReadOnlyList<LabCategory> LabCategories { get; init; } = Array.Empty<LabCategory>();
}
