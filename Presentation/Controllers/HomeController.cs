using System.Diagnostics;
using Business.Services;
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
    private readonly IEligibilityService _eligibility;

    public HomeController(ILogger<HomeController> logger, LabSafetyDbContext db, IEligibilityService eligibility)
    {
        _logger = logger;
        _db = db;
        _eligibility = eligibility;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var soon = today.AddDays(30);

        var categories = await _db.LabCategories
            .Include(x => x.RequiredTrainings)
            .OrderBy(x => x.Name)
            .ToListAsync();
        var persons = await _db.Persons.AsNoTracking().ToListAsync();
        var records = await _db.TrainingRecords.AsNoTracking().ToListAsync();

        var compliance = categories
            .Select(category =>
            {
                var required = category.RequiredTrainings.Select(x => x.TrainingTypeId).ToList();
                var eligible = persons.Count(person => _eligibility.Check(
                    records.Where(record => record.PersonId == person.Id),
                    required,
                    today).IsEligible);

                return new CategoryComplianceRow(category.Name, eligible, persons.Count);
            })
            .ToList();

        var model = new DashboardViewModel
        {
            PersonCount = persons.Count,
            LabCount = await _db.Labs.CountAsync(),
            ExpiringSoonCount = records.Count(x => x.ExpiresOn >= today && x.ExpiresOn <= soon),
            PendingExceptionCount = await _db.AccessExceptions.CountAsync(x => x.Status == ExceptionStatus.Requested),
            RecentAudit = await _db.AuditEntries
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync(),
            RecentChecks = await _db.AuditEntries
                .Where(x => x.EntityType == "EligibilityCheck")
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync(),
            CategoryCompliance = compliance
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
