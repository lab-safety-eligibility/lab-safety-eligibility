using Business.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.Repositories;

namespace Presentation.Controllers;

public class AuditController : Controller
{
    private readonly IAuditRepository _audit;

    public AuditController(IAuditRepository audit)
    {
        _audit = audit;
    }

    public async Task<IActionResult> Index(int count = 20)
    {
        var entries = await _audit.ListRecentAsync(count);
        return View(entries);
    }

    public async Task<IActionResult> Export()
    {
        var entries = await _audit.ListRecentAsync(1000);
        var csv = AuditExportService.ToCsv(entries);
        return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", "audit.csv");
    }
}
