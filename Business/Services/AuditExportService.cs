using System.Text;
using Shared.Entities;

namespace Business.Services;

public static class AuditExportService
{
    public static string ToCsv(IEnumerable<AuditEntry> entries)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Actor,Action,EntityType,EntityId,Details");

        foreach (var entry in entries)
        {
            builder.AppendLine(string.Join(
                ",",
                Escape(entry.Actor),
                Escape(entry.Action),
                Escape(entry.EntityType),
                Escape(entry.EntityId),
                Escape(entry.Details)));
        }

        return builder.ToString();
    }

    private static string Escape(string? value)
    {
        var text = value ?? string.Empty;

        if (text.Contains(',') || text.Contains('"') || text.Contains('\n') || text.Contains('\r'))
        {
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        return text;
    }
}
