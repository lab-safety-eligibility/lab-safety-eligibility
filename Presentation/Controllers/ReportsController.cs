using System.Text;
using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;

namespace Presentation.Controllers;

[Authorize(Roles = "Coordinator,Technician")]
public class ReportsController : Controller
{
    private readonly LabSafetyDbContext _db;
    private readonly IEligibilityService _eligibility;

    public ReportsController(LabSafetyDbContext db, IEligibilityService eligibility)
    {
        _db = db;
        _eligibility = eligibility;
    }

    public async Task<IActionResult> Index(DateOnly? asOf)
    {
        return View(await BuildAsync(asOf ?? DateOnly.FromDateTime(DateTime.UtcNow)));
    }

    public async Task<IActionResult> Export(DateOnly? asOf)
    {
        var model = await BuildAsync(asOf ?? DateOnly.FromDateTime(DateTime.UtcNow));
        var csv = new StringBuilder();
        csv.AppendLine("Category,Persons,Eligible,NotEligible,ExpiringSoon,RequiredTrainings");

        foreach (var row in model.Rows)
        {
            csv.AppendLine(string.Join(
                ",",
                Escape(row.CategoryName),
                row.PersonCount,
                row.EligibleCount,
                row.PersonCount - row.EligibleCount,
                row.ExpiringSoonCount,
                Escape(string.Join("; ", row.RequiredTrainings))));
        }

        return File(
            Encoding.UTF8.GetBytes(csv.ToString()),
            "text/csv",
            $"compliance-{model.AsOf:yyyy-MM-dd}.csv");
    }

    private async Task<ComplianceReportViewModel> BuildAsync(DateOnly asOf)
    {
        var categories = await _db.LabCategories
            .Include(x => x.RequiredTrainings)
            .ThenInclude(x => x.TrainingType)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var persons = await _db.Persons.AsNoTracking().OrderBy(x => x.FullName).ToListAsync();
        var records = await _db.TrainingRecords.AsNoTracking().ToListAsync();
        var soon = asOf.AddDays(30);
        var rows = new List<ComplianceRow>();

        foreach (var category in categories)
        {
            var requiredIds = category.RequiredTrainings
                .Select(x => x.TrainingTypeId)
                .Distinct()
                .ToList();

            var eligible = 0;
            var expiring = 0;

            foreach (var person in persons)
            {
                var personRecords = records.Where(x => x.PersonId == person.Id).ToList();
                var result = _eligibility.Check(personRecords, requiredIds, asOf);
                if (result.IsEligible)
                {
                    eligible++;
                }

                expiring += personRecords.Count(x =>
                    requiredIds.Contains(x.TrainingTypeId) &&
                    x.ExpiresOn >= asOf &&
                    x.ExpiresOn <= soon);
            }

            rows.Add(new ComplianceRow(
                category.Name,
                persons.Count,
                eligible,
                expiring,
                category.RequiredTrainings
                    .Select(x => x.TrainingType.Name)
                    .OrderBy(x => x)
                    .ToList()));
        }

        return new ComplianceReportViewModel { AsOf = asOf, Rows = rows };
    }

    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}
