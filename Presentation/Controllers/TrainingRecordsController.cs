using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;
using Shared.Entities;
using Shared.Repositories;

namespace Presentation.Controllers;

public class TrainingRecordsController : Controller
{
    private readonly IPersonRepository _persons;
    private readonly ITrainingRecordRepository _records;
    private readonly TrainingRecordQueryService _query;
    private readonly TrainingRecordCsvImportService _import;
    private readonly LabSafetyDbContext _db;
    private readonly AuditService _audit;

    public TrainingRecordsController(
        IPersonRepository persons,
        ITrainingRecordRepository records,
        TrainingRecordQueryService query,
        TrainingRecordCsvImportService import,
        LabSafetyDbContext db,
        AuditService audit)
    {
        _persons = persons;
        _records = records;
        _query = query;
        _import = import;
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(Guid? personId, Guid? trainingTypeId, int page = 1)
    {
        var persons = await _persons.ListAsync();
        var selectedPersonId = personId ?? persons.FirstOrDefault()?.Id;

        var personRecords = selectedPersonId is null
            ? new List<TrainingRecord>()
            : (await _records.ListForPersonAsync(selectedPersonId.Value)).ToList();

        var trainingTypes = personRecords
            .Select(x => x.TrainingType)
            .GroupBy(x => x.Id)
            .Select(group => group.First())
            .OrderBy(x => x.Name)
            .ToList();

        var paged = selectedPersonId is null
            ? new PagedResult<TrainingRecord>(Array.Empty<TrainingRecord>(), 0, 1, 10)
            : await _query.SearchAsync(selectedPersonId.Value, trainingTypeId, page, 10);

        return View(new TrainingRecordsViewModel
        {
            Persons = persons,
            PersonId = selectedPersonId,
            TrainingTypeId = trainingTypeId,
            TrainingTypes = trainingTypes,
            Records = paged
        });
    }

    [Authorize(Roles = "Coordinator,Technician")]
    [HttpGet]
    public IActionResult Import()
    {
        return View(new TrainingRecordImportViewModel());
    }

    [Authorize(Roles = "Coordinator,Technician")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Choose a CSV file.");
            return View(new TrainingRecordImportViewModel());
        }

        using var reader = new StreamReader(file.OpenReadStream());
        var csv = await reader.ReadToEndAsync();

        var persons = (await _db.Persons.AsNoTracking().ToListAsync())
            .ToDictionary(x => x.Email, StringComparer.OrdinalIgnoreCase);
        var trainingTypes = (await _db.TrainingTypes.AsNoTracking().ToListAsync())
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        var result = _import.Parse(csv, persons, trainingTypes);
        if (result.Records.Count > 0)
        {
            _db.TrainingRecords.AddRange(result.Records);
            await _db.SaveChangesAsync();
            await _audit.RecordAsync(
                User.Identity?.Name ?? "unknown",
                "Import",
                "TrainingRecord",
                file.FileName,
                $"Imported {result.ImportedCount} record(s).");
        }

        return View(new TrainingRecordImportViewModel
        {
            ImportedCount = result.ImportedCount,
            Errors = result.Errors
        });
    }
}
