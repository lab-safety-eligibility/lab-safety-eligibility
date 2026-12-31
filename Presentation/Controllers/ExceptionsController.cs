using System.Security.Claims;
using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Entities;
using Shared.Enums;
using Shared.Repositories;

namespace Presentation.Controllers;

[Authorize]
public class ExceptionsController : Controller
{
    private const int MaxDurationDays = 14;
    private readonly LabSafetyDbContext _db;
    private readonly ExceptionApprovalService _approval;
    private readonly AuditService _audit;

    public ExceptionsController(
        LabSafetyDbContext db,
        ExceptionApprovalService approval,
        AuditService audit)
    {
        _db = db;
        _approval = approval;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        var exceptions = await _db.AccessExceptions
            .Include(x => x.Person)
            .Include(x => x.LabCategory)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return View(exceptions);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(await BuildRequestAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExceptionRequestViewModel model)
    {
        if (model.EndsOn < model.StartsOn)
        {
            ModelState.AddModelError(nameof(model.EndsOn), "The end date must be on or after the start date.");
        }

        if (model.EndsOn.DayNumber - model.StartsOn.DayNumber > MaxDurationDays)
        {
            ModelState.AddModelError(nameof(model.EndsOn), $"The exception must not exceed {MaxDurationDays} days.");
        }

        if (!await _db.Persons.AnyAsync(x => x.Id == model.PersonId))
        {
            ModelState.AddModelError(nameof(model.PersonId), "Select a person.");
        }

        if (!await _db.LabCategories.AnyAsync(x => x.Id == model.LabCategoryId))
        {
            ModelState.AddModelError(nameof(model.LabCategoryId), "Select a lab category.");
        }

        if (!ModelState.IsValid)
        {
            var viewModel = await BuildRequestAsync();
            viewModel.PersonId = model.PersonId;
            viewModel.LabCategoryId = model.LabCategoryId;
            viewModel.Reason = model.Reason;
            viewModel.StartsOn = model.StartsOn;
            viewModel.EndsOn = model.EndsOn;
            return View(viewModel);
        }

        var exception = new AccessException
        {
            PersonId = model.PersonId,
            LabCategoryId = model.LabCategoryId,
            Reason = model.Reason,
            StartsOn = model.StartsOn,
            EndsOn = model.EndsOn,
            Status = ExceptionStatus.Requested,
            RequestedBy = User.Identity?.Name ?? "unknown"
        };

        _db.AccessExceptions.Add(exception);
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Request",
            "AccessException",
            exception.Id.ToString(),
            $"{model.StartsOn:yyyy-MM-dd} to {model.EndsOn:yyyy-MM-dd}");

        TempData["Message"] = "Exception request created.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Coordinator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(Guid id)
    {
        var personId = CurrentPersonId();
        if (personId == Guid.Empty)
        {
            TempData["Error"] = "The signed-in account has no person id.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _approval.ApproveAsync(id, PersonRole.Coordinator, personId);
            await _audit.RecordAsync(
                User.Identity?.Name ?? "unknown",
                "Approve",
                "AccessException",
                id.ToString());
            TempData["Message"] = "Exception approved.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Coordinator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(Guid id)
    {
        var personId = CurrentPersonId();
        var exception = await _db.AccessExceptions.FindAsync(id);
        if (exception is null)
        {
            TempData["Error"] = "Exception not found.";
            return RedirectToAction(nameof(Index));
        }

        if (exception.PersonId == personId)
        {
            TempData["Error"] = "A person cannot decide their own exception.";
            return RedirectToAction(nameof(Index));
        }

        if (exception.Status != ExceptionStatus.Requested)
        {
            TempData["Error"] = "Only a requested exception can be rejected.";
            return RedirectToAction(nameof(Index));
        }

        exception.Status = ExceptionStatus.Rejected;
        exception.ApprovedBy = personId.ToString();
        await _db.SaveChangesAsync();
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Reject",
            "AccessException",
            id.ToString());

        TempData["Message"] = "Exception rejected.";
        return RedirectToAction(nameof(Index));
    }

    private Guid CurrentPersonId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }

    private async Task<ExceptionRequestViewModel> BuildRequestAsync()
    {
        return new ExceptionRequestViewModel
        {
            Persons = await _db.Persons.OrderBy(x => x.FullName).ToListAsync(),
            LabCategories = await _db.LabCategories.OrderBy(x => x.Name).ToListAsync()
        };
    }
}
