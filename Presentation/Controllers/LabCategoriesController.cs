using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Entities;

namespace Presentation.Controllers;

[Authorize(Roles = "Coordinator")]
public class LabCategoriesController : Controller
{
    private readonly LabSafetyDbContext _db;
    private readonly AuditService _audit;

    public LabCategoriesController(LabSafetyDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _db.LabCategories
            .Include(x => x.RequiredTrainings)
            .ThenInclude(x => x.TrainingType)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new LabCategoryFormViewModel
        {
            TrainingTypes = await LoadTrainingTypesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LabCategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.TrainingTypes = await LoadTrainingTypesAsync();
            return View(model);
        }

        var category = new LabCategory { Name = model.Name };
        foreach (var id in model.RequiredTrainingTypeIds.Distinct())
        {
            category.RequiredTrainings.Add(new LabCategoryTrainingRequirement { TrainingTypeId = id });
        }

        _db.LabCategories.Add(category);
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Create",
            "LabCategory",
            category.Id.ToString(),
            category.Name);

        TempData["Message"] = "Lab category created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var category = await _db.LabCategories
            .Include(x => x.RequiredTrainings)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        return View(new LabCategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            RequiredTrainingTypeIds = category.RequiredTrainings.Select(x => x.TrainingTypeId).ToList(),
            TrainingTypes = await LoadTrainingTypesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, LabCategoryFormViewModel model)
    {
        var category = await _db.LabCategories
            .Include(x => x.RequiredTrainings)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.TrainingTypes = await LoadTrainingTypesAsync();
            return View(model);
        }

        category.Name = model.Name;
        category.RequiredTrainings.Clear();
        foreach (var trainingTypeId in model.RequiredTrainingTypeIds.Distinct())
        {
            category.RequiredTrainings.Add(new LabCategoryTrainingRequirement { TrainingTypeId = trainingTypeId });
        }

        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Update",
            "LabCategory",
            category.Id.ToString(),
            category.Name);

        TempData["Message"] = "Lab category updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var category = await _db.LabCategories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        if (await _db.Labs.AnyAsync(x => x.LabCategoryId == id))
        {
            TempData["Error"] = "The category still has labs and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.LabCategories.Remove(category);
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Delete",
            "LabCategory",
            category.Id.ToString(),
            category.Name);

        TempData["Message"] = "Lab category deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IReadOnlyList<TrainingType>> LoadTrainingTypesAsync()
    {
        return await _db.TrainingTypes.OrderBy(x => x.Name).ToListAsync();
    }
}
