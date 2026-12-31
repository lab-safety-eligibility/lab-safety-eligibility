using Business.Services;

namespace Presentation.Models;

public class EligibilityPassViewModel
{
    public Guid PersonId { get; init; }
    public Guid LabId { get; init; }
    public string PersonName { get; init; } = string.Empty;
    public string PersonEmail { get; init; } = string.Empty;
    public string LabName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public DateOnly CheckDate { get; init; }
    public EligibilityResult Result { get; init; } = new(false, Array.Empty<Guid>(), Array.Empty<Guid>());
    public IReadOnlyList<string> MissingTrainingNames { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> ExpiredTrainingNames { get; init; } = Array.Empty<string>();
    public string VerificationCode { get; init; } = string.Empty;
}
