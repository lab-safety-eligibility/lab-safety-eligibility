using Shared.Entities;

namespace Presentation.Models;

public class DashboardViewModel
{
    public int PersonCount { get; init; }
    public int LabCount { get; init; }
    public int ExpiringSoonCount { get; init; }
    public int PendingExceptionCount { get; init; }
    public IReadOnlyList<AuditEntry> RecentAudit { get; init; } = Array.Empty<AuditEntry>();
}
