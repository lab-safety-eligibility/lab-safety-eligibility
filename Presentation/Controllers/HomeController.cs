using System.Diagnostics;
using DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Enums;

namespace Presentation.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly LabSafetyDbContext _db;

    public HomeController(ILogger<HomeController> logger, LabSafetyDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var soon = today.AddDays(30);

        var model = new DashboardViewModel
        {
            PersonCount = await _db.Persons.CountAsync(),
            LabCount = await _db.Labs.CountAsync(),
            ExpiringSoonCount = await _db.TrainingRecords.CountAsync(x => x.ExpiresOn >= today && x.ExpiresOn <= soon),
            PendingExceptionCount = await _db.AccessExceptions.CountAsync(x => x.Status == ExceptionStatus.Requested),
            RecentAudit = await _db.AuditEntries
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
