using System.Security.Claims;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Entities;
using Shared.Enums;

namespace Presentation.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly LabSafetyDbContext _db;

    public NotificationsController(LabSafetyDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var personId = CurrentPersonId();
        if (personId == Guid.Empty)
        {
            return View(new NotificationsViewModel());
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var soon = today.AddDays(30);
        var readKeys = await _db.NotificationReads
            .Where(x => x.PersonId == personId)
            .Select(x => x.Key)
            .ToListAsync();

        var items = new List<NotificationItem>();
        var expiring = await _db.TrainingRecords
            .Include(x => x.TrainingType)
            .Where(x => x.PersonId == personId && x.ExpiresOn >= today && x.ExpiresOn <= soon)
            .OrderBy(x => x.ExpiresOn)
            .ToListAsync();

        foreach (var record in expiring)
        {
            var key = $"training:{record.Id}";
            items.Add(new NotificationItem(
                key,
                "Training",
                $"{record.TrainingType.Name} expires soon",
                $"Expires on {record.ExpiresOn:yyyy-MM-dd}.",
                readKeys.Contains(key)));
        }

        var exceptionsQuery = _db.AccessExceptions
            .Include(x => x.Person)
            .Include(x => x.LabCategory)
            .Where(x => x.Status == ExceptionStatus.Requested);

        if (!User.IsInRole("Coordinator"))
        {
            exceptionsQuery = exceptionsQuery.Where(x => x.PersonId == personId);
        }

        var exceptions = await exceptionsQuery
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        foreach (var exception in exceptions)
        {
            var key = $"exception:{exception.Id}";
            items.Add(new NotificationItem(
                key,
                "Exception",
                $"Exception for {exception.Person.FullName}",
                $"{exception.LabCategory.Name}, {exception.StartsOn:yyyy-MM-dd} to {exception.EndsOn:yyyy-MM-dd}.",
                readKeys.Contains(key)));
        }

        return View(new NotificationsViewModel
        {
            Items = items
                .OrderBy(x => x.IsRead)
                .ThenBy(x => x.Kind)
                .ThenBy(x => x.Title)
                .ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(string key)
    {
        var personId = CurrentPersonId();
        if (personId == Guid.Empty || string.IsNullOrWhiteSpace(key))
        {
            return RedirectToAction(nameof(Index));
        }

        await MarkAsync(personId, key);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        var personId = CurrentPersonId();
        if (personId == Guid.Empty)
        {
            return RedirectToAction(nameof(Index));
        }

        var model = await BuildKeysAsync(personId);
        foreach (var key in model)
        {
            await MarkAsync(personId, key);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IReadOnlyList<string>> BuildKeysAsync(Guid personId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var soon = today.AddDays(30);
        var keys = new List<string>();

        var trainingKeys = await _db.TrainingRecords
            .Where(x => x.PersonId == personId && x.ExpiresOn >= today && x.ExpiresOn <= soon)
            .Select(x => x.Id)
            .ToListAsync();
        keys.AddRange(trainingKeys.Select(id => $"training:{id}"));

        var exceptionsQuery = _db.AccessExceptions
            .Where(x => x.Status == ExceptionStatus.Requested);

        if (!User.IsInRole("Coordinator"))
        {
            exceptionsQuery = exceptionsQuery.Where(x => x.PersonId == personId);
        }

        var exceptionKeys = await exceptionsQuery.Select(x => x.Id).ToListAsync();
        keys.AddRange(exceptionKeys.Select(id => $"exception:{id}"));
        return keys;
    }

    private async Task MarkAsync(Guid personId, string key)
    {
        if (key.Length > 160)
        {
            return;
        }

        if (await _db.NotificationReads.AnyAsync(x => x.PersonId == personId && x.Key == key))
        {
            return;
        }

        _db.NotificationReads.Add(new NotificationRead
        {
            PersonId = personId,
            Key = key
        });
        await _db.SaveChangesAsync();
    }

    private Guid CurrentPersonId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }
}
