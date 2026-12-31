using System.Security.Claims;
using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Entities;

namespace Presentation.Controllers;

[Authorize(Roles = "Coordinator")]
public class PersonsController : Controller
{
    private readonly LabSafetyDbContext _db;
    private readonly AuditService _audit;
    private readonly IEligibilityService _eligibility;

    public PersonsController(LabSafetyDbContext db, AuditService audit, IEligibilityService eligibility)
    {
        _db = db;
        _audit = audit;
        _eligibility = eligibility;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _db.Persons.OrderBy(x => x.FullName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var person = await _db.Persons.FindAsync(id);
        if (person is null)
        {
            return NotFound();
        }

        var trainings = await _db.TrainingRecords
            .Include(x => x.TrainingType)
            .Where(x => x.PersonId == id)
            .OrderBy(x => x.ExpiresOn)
            .ToListAsync();

        var exceptions = await _db.AccessExceptions
            .Include(x => x.LabCategory)
            .Where(x => x.PersonId == id)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        var labs = await _db.Labs
            .Include(x => x.LabCategory)
            .ThenInclude(x => x.RequiredTrainings)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var asOf = DateOnly.FromDateTime(DateTime.UtcNow);
        var rows = labs
            .Select(lab => new PersonLabEligibilityRow(
                lab,
                _eligibility.Check(
                    trainings,
                    lab.LabCategory.RequiredTrainings.Select(x => x.TrainingTypeId),
                    asOf)))
            .ToList();

        return View(new PersonProfileViewModel
        {
            Person = person,
            Trainings = trainings,
            Exceptions = exceptions,
            LabEligibility = rows,
            AsOf = asOf
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PersonFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PersonFormViewModel model)
    {
        if (await _db.Persons.AnyAsync(x => x.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "A person with this email already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var person = new Person
        {
            FullName = model.FullName,
            Email = model.Email,
            Role = model.Role
        };

        _db.Persons.Add(person);
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Create",
            "Person",
            person.Id.ToString(),
            person.Email);

        TempData["Message"] = "Person created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var person = await _db.Persons.FindAsync(id);
        if (person is null)
        {
            return NotFound();
        }

        return View(new PersonFormViewModel
        {
            Id = person.Id,
            FullName = person.FullName,
            Email = person.Email,
            Role = person.Role
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, PersonFormViewModel model)
    {
        var person = await _db.Persons.FindAsync(id);
        if (person is null)
        {
            return NotFound();
        }

        if (await _db.Persons.AnyAsync(x => x.Id != id && x.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "A person with this email already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        person.FullName = model.FullName;
        person.Email = model.Email;
        person.Role = model.Role;
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Update",
            "Person",
            person.Id.ToString(),
            person.Email);

        TempData["Message"] = "Person updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var person = await _db.Persons.FindAsync(id);
        if (person is null)
        {
            return NotFound();
        }

        var current = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(current, out var currentId) && currentId == person.Id)
        {
            TempData["Error"] = "You cannot delete the signed-in account.";
            return RedirectToAction(nameof(Index));
        }

        _db.Persons.Remove(person);
        try
        {
            await _db.SaveChangesAsync();
            await _audit.RecordAsync(
                User.Identity?.Name ?? "unknown",
                "Delete",
                "Person",
                person.Id.ToString(),
                person.Email);
            TempData["Message"] = "Person deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "The person is referenced by other records and cannot be deleted.";
        }

        return RedirectToAction(nameof(Index));
    }
}
