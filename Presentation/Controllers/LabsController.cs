using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Entities;

namespace Presentation.Controllers;

[Authorize(Roles = "Coordinator")]
public class LabsController : Controller
{
    private readonly LabSafetyDbContext _db;
    private readonly AuditService _audit;

    public LabsController(LabSafetyDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        var labs = await _db.Labs
            .Include(x => x.LabCategory)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(labs);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new LabFormViewModel
        {
            LabCategories = await LoadCategoriesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LabFormViewModel model)
    {
        if (!await _db.LabCategories.AnyAsync(x => x.Id == model.LabCategoryId))
        {
            ModelState.AddModelError(nameof(model.LabCategoryId), "Select a lab category.");
        }

        if (!ModelState.IsValid)
        {
            model.LabCategories = await LoadCategoriesAsync();
            return View(model);
        }

        var lab = new Lab
        {
            Name = model.Name,
            LabCategoryId = model.LabCategoryId
        };

        _db.Labs.Add(lab);
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Create",
            "Lab",
            lab.Id.ToString(),
            lab.Name);

        TempData["Message"] = "Lab created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var lab = await _db.Labs.FindAsync(id);
        if (lab is null)
        {
            return NotFound();
        }

        return View(new LabFormViewModel
        {
            Id = lab.Id,
            Name = lab.Name,
            LabCategoryId = lab.LabCategoryId,
            LabCategories = await LoadCategoriesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, LabFormViewModel model)
    {
        var lab = await _db.Labs.FindAsync(id);
        if (lab is null)
        {
            return NotFound();
        }

        if (!await _db.LabCategories.AnyAsync(x => x.Id == model.LabCategoryId))
        {
            ModelState.AddModelError(nameof(model.LabCategoryId), "Select a lab category.");
        }

        if (!ModelState.IsValid)
        {
            model.LabCategories = await LoadCategoriesAsync();
            return View(model);
        }

        lab.Name = model.Name;
        lab.LabCategoryId = model.LabCategoryId;
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Update",
            "Lab",
            lab.Id.ToString(),
            lab.Name);

        TempData["Message"] = "Lab updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var lab = await _db.Labs.FindAsync(id);
        if (lab is null)
        {
            return NotFound();
        }

        _db.Labs.Remove(lab);
        try
        {
            await _db.SaveChangesAsync();
            await _audit.RecordAsync(
                User.Identity?.Name ?? "unknown",
                "Delete",
                "Lab",
                lab.Id.ToString(),
                lab.Name);
            TempData["Message"] = "Lab deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "The lab is referenced by other records and cannot be deleted.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IReadOnlyList<LabCategory>> LoadCategoriesAsync()
    {
        return await _db.LabCategories.OrderBy(x => x.Name).ToListAsync();
    }
}
