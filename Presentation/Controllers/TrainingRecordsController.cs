using Business.Services;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models;
using Shared.Entities;
using Shared.Repositories;

namespace Presentation.Controllers;

public class TrainingRecordsController : Controller
{
    private readonly IPersonRepository _persons;
    private readonly ITrainingRecordRepository _records;
    private readonly TrainingRecordQueryService _query;

    public TrainingRecordsController(
        IPersonRepository persons,
        ITrainingRecordRepository records,
        TrainingRecordQueryService query)
    {
        _persons = persons;
        _records = records;
        _query = query;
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
}
