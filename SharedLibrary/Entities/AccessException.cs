using SharedLibrary.Enums;

namespace SharedLibrary.Entities;

public class AccessException
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public Guid LabCategoryId { get; set; }
    public LabCategory LabCategory { get; set; } = null!;
    public string Reason { get; set; } = string.Empty;
    public DateOnly StartsOn { get; set; }
    public DateOnly EndsOn { get; set; }
    public ExceptionStatus Status { get; set; } = ExceptionStatus.Requested;
    public string RequestedBy { get; set; } = string.Empty;
    public string? ApprovedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
