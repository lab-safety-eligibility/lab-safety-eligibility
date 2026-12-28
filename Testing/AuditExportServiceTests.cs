using Business.Services;
using Shared.Entities;

namespace Testing;

public class AuditExportServiceTests
{
    [Fact]
    public void ToCsv_IncludesHeaderAndRows()
    {
        var entries = new[]
        {
            new AuditEntry
            {
                Actor = "Alihan",
                Action = "Approve",
                EntityType = "AccessException",
                EntityId = "42",
                Details = "Approved for 7 days"
            }
        };

        var csv = AuditExportService.ToCsv(entries);

        Assert.Contains("Actor,Action,EntityType,EntityId,Details", csv);
        Assert.Contains("Alihan,Approve,AccessException,42,Approved for 7 days", csv);
    }

    [Fact]
    public void ToCsv_EscapesCommasAndQuotes()
    {
        var entries = new[]
        {
            new AuditEntry
            {
                Actor = "A",
                Action = "B",
                EntityType = "C",
                EntityId = "D",
                Details = "one, \"two\""
            }
        };

        var csv = AuditExportService.ToCsv(entries);

        Assert.Contains("\"one, \"\"two\"\"\"", csv);
    }
}
