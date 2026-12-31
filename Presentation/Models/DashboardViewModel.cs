using Shared.Entities;

namespace Presentation.Models;

public record CategoryComplianceRow(string Name, int Eligible, int Total)
{
    public int Percentage => Total == 0 ? 0 : (int)Math.Round(Eligible * 100.0 / Total);
}

public class DashboardViewModel
{
    public int PersonCount { get; init; }
    public int LabCount { get; init; }
    public int ExpiringSoonCount { get; init; }
    public int PendingExceptionCount { get; init; }
    public IReadOnlyList<AuditEntry> RecentAudit { get; init; } = Array.Empty<AuditEntry>();
    public IReadOnlyList<AuditEntry> RecentChecks { get; init; } = Array.Empty<AuditEntry>();
    public IReadOnlyList<CategoryComplianceRow> CategoryCompliance { get; init; } = Array.Empty<CategoryComplianceRow>();
}
