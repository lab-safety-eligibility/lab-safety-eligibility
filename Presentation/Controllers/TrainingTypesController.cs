using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Entities;

namespace Presentation.Controllers;

[Authorize(Roles = "Coordinator")]
public class TrainingTypesController : Controller
{
    private readonly LabSafetyDbContext _db;
    private readonly AuditService _audit;

    public TrainingTypesController(LabSafetyDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _db.TrainingTypes.OrderBy(x => x.Name).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new TrainingTypeFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TrainingTypeFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var trainingType = new TrainingType
        {
            Name = model.Name,
            ValidityMonths = model.ValidityMonths
        };

        _db.TrainingTypes.Add(trainingType);
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Create",
            "TrainingType",
            trainingType.Id.ToString(),
            trainingType.Name);

        TempData["Message"] = "Training type created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var trainingType = await _db.TrainingTypes.FindAsync(id);
        if (trainingType is null)
        {
            return NotFound();
        }

        return View(new TrainingTypeFormViewModel
        {
            Id = trainingType.Id,
            Name = trainingType.Name,
            ValidityMonths = trainingType.ValidityMonths
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, TrainingTypeFormViewModel model)
    {
        var trainingType = await _db.TrainingTypes.FindAsync(id);
        if (trainingType is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        trainingType.Name = model.Name;
        trainingType.ValidityMonths = model.ValidityMonths;
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Update",
            "TrainingType",
            trainingType.Id.ToString(),
            trainingType.Name);

        TempData["Message"] = "Training type updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var trainingType = await _db.TrainingTypes.FindAsync(id);
        if (trainingType is null)
        {
            return NotFound();
        }

        var used = await _db.TrainingRecords.AnyAsync(x => x.TrainingTypeId == id)
            || await _db.LabCategoryTrainingRequirements.AnyAsync(x => x.TrainingTypeId == id);

        if (used)
        {
            TempData["Error"] = "The training type is in use and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.TrainingTypes.Remove(trainingType);
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Delete",
            "TrainingType",
            trainingType.Id.ToString(),
            trainingType.Name);

        TempData["Message"] = "Training type deleted.";
        return RedirectToAction(nameof(Index));
    }
}
