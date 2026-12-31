using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Repositories;

namespace Presentation.Controllers;

public class EligibilityController : Controller
{
    private readonly IPersonRepository _persons;
    private readonly ILabRepository _labs;
    private readonly IEligibilityService _eligibility;
    private readonly LabSafetyDbContext _db;

    public EligibilityController(
        IPersonRepository persons,
        ILabRepository labs,
        IEligibilityService eligibility,
        LabSafetyDbContext db)
    {
        _persons = persons;
        _labs = labs;
        _eligibility = eligibility;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await BuildModelAsync(null, null, DateOnly.FromDateTime(DateTime.UtcNow), null));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Guid personId, Guid labId, DateOnly checkDate)
    {
        if (personId == Guid.Empty || labId == Guid.Empty)
        {
            ModelState.AddModelError(string.Empty, "Select a person and a lab.");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildModelAsync(personId, labId, checkDate, null));
        }

        var result = await _eligibility.CheckForLabAsync(personId, labId, checkDate);
        var trainingIds = result.MissingTrainingTypeIds
            .Concat(result.ExpiredTrainingTypeIds)
            .Distinct()
            .ToList();

        var names = await _db.TrainingTypes
            .Where(x => trainingIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Name);

        return View(await BuildModelAsync(
            personId,
            labId,
            checkDate,
            result,
            result.MissingTrainingTypeIds.Select(id => names.GetValueOrDefault(id, id.ToString())).ToList(),
            result.ExpiredTrainingTypeIds.Select(id => names.GetValueOrDefault(id, id.ToString())).ToList()));
    }

    private async Task<EligibilityViewModel> BuildModelAsync(
        Guid? personId,
        Guid? labId,
        DateOnly checkDate,
        EligibilityResult? result,
        IReadOnlyList<string>? missingNames = null,
        IReadOnlyList<string>? expiredNames = null)
    {
        var persons = await _persons.ListAsync();
        var labs = await _labs.ListAsync();

        return new EligibilityViewModel
        {
            Persons = persons,
            Labs = labs,
            PersonId = personId,
            LabId = labId,
            CheckDate = checkDate,
            PersonName = persons.FirstOrDefault(x => x.Id == personId)?.FullName,
            LabName = labs.FirstOrDefault(x => x.Id == labId)?.Name,
            Result = result,
            MissingTrainingNames = missingNames ?? Array.Empty<string>(),
            ExpiredTrainingNames = expiredNames ?? Array.Empty<string>()
        };
    }
}
