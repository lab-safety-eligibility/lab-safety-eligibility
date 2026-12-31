using System.Security.Cryptography;
using System.Text;
using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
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
    private readonly AuditService _audit;

    public EligibilityController(
        IPersonRepository persons,
        ILabRepository labs,
        IEligibilityService eligibility,
        LabSafetyDbContext db,
        AuditService audit)
    {
        _persons = persons;
        _labs = labs;
        _eligibility = eligibility;
        _db = db;
        _audit = audit;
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

        await _audit.RecordAsync(
            User.Identity?.Name ?? "anonymous",
            "Check",
            "EligibilityCheck",
            personId.ToString(),
            $"{labId} on {checkDate:yyyy-MM-dd}: {(result.IsEligible ? "eligible" : "not eligible")}");

        return View(await BuildModelAsync(
            personId,
            labId,
            checkDate,
            result,
            result.MissingTrainingTypeIds.Select(id => names.GetValueOrDefault(id, id.ToString())).ToList(),
            result.ExpiredTrainingTypeIds.Select(id => names.GetValueOrDefault(id, id.ToString())).ToList()));
    }

    [Authorize(Roles = "Coordinator,Technician")]
    [HttpGet]
    public async Task<IActionResult> Pass(Guid personId, Guid labId, DateOnly? date)
    {
        if (personId == Guid.Empty || labId == Guid.Empty)
        {
            return BadRequest();
        }

        var checkDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var person = await _persons.GetByIdAsync(personId);
        var lab = await _labs.GetByIdAsync(labId);
        if (person is null || lab is null)
        {
            return NotFound();
        }

        var result = await _eligibility.CheckForLabAsync(personId, labId, checkDate);
        var trainingIds = result.MissingTrainingTypeIds
            .Concat(result.ExpiredTrainingTypeIds)
            .Distinct()
            .ToList();

        var names = await _db.TrainingTypes
            .Where(x => trainingIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Name);

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(
            $"{personId}:{labId}:{checkDate:yyyy-MM-dd}:{result.IsEligible}"));
        var code = Convert.ToHexString(hash)[..12];

        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "PrintPass",
            "EligibilityCheck",
            personId.ToString(),
            $"{lab.Name} on {checkDate:yyyy-MM-dd}: {(result.IsEligible ? "eligible" : "not eligible")}");

        return View(new EligibilityPassViewModel
        {
            PersonId = personId,
            LabId = labId,
            PersonName = person.FullName,
            PersonEmail = person.Email,
            LabName = lab.Name,
            CategoryName = lab.LabCategory.Name,
            CheckDate = checkDate,
            Result = result,
            MissingTrainingNames = result.MissingTrainingTypeIds
                .Select(id => names.GetValueOrDefault(id, id.ToString()))
                .ToList(),
            ExpiredTrainingNames = result.ExpiredTrainingTypeIds
                .Select(id => names.GetValueOrDefault(id, id.ToString()))
                .ToList(),
            VerificationCode = code
        });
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
