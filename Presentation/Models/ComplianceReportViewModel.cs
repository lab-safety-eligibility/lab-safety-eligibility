namespace Presentation.Models;

public record ComplianceRow(
    string CategoryName,
    int PersonCount,
    int EligibleCount,
    int ExpiringSoonCount,
    IReadOnlyList<string> RequiredTrainings);

public class ComplianceReportViewModel
{
    public DateOnly AsOf { get; init; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public IReadOnlyList<ComplianceRow> Rows { get; init; } = Array.Empty<ComplianceRow>();
    public int CategoryCount => Rows.Count;
    public int EligibleTotal => Rows.Sum(x => x.EligibleCount);
    public int NotEligibleTotal => Rows.Sum(x => x.PersonCount - x.EligibleCount);
    public int ExpiringSoonTotal => Rows.Sum(x => x.ExpiringSoonCount);
}
