using Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers.Api;

[ApiController]
[Route("api/eligibility")]
public class EligibilityApiController : ControllerBase
{
    private readonly IEligibilityService _eligibility;

    public EligibilityApiController(IEligibilityService eligibility)
    {
        _eligibility = eligibility;
    }

    [HttpGet]
    public async Task<ActionResult<EligibilityApiResponse>> Get(
        [FromQuery] Guid personId,
        [FromQuery] Guid labId,
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        if (personId == Guid.Empty || labId == Guid.Empty)
        {
            return BadRequest(new { error = "personId and labId are required." });
        }

        var checkDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _eligibility.CheckForLabAsync(personId, labId, checkDate, cancellationToken);

        return Ok(new EligibilityApiResponse(
            personId,
            labId,
            checkDate,
            result.IsEligible,
            result.MissingTrainingTypeIds,
            result.ExpiredTrainingTypeIds));
    }
}

public record EligibilityApiResponse(
    Guid PersonId,
    Guid LabId,
    DateOnly CheckDate,
    bool IsEligible,
    IReadOnlyList<Guid> MissingTrainingTypeIds,
    IReadOnlyList<Guid> ExpiredTrainingTypeIds);
