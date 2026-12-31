using System.Security.Claims;
using Business.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Enums;

namespace Presentation.Controllers.Api;

[ApiController]
[Route("api/exceptions")]
[Authorize(Roles = "Coordinator")]
public class ExceptionsApiController : ControllerBase
{
    private readonly LabSafetyDbContext _db;
    private readonly ExceptionApprovalService _approval;
    private readonly AuditService _audit;

    public ExceptionsApiController(
        LabSafetyDbContext db,
        ExceptionApprovalService approval,
        AuditService audit)
    {
        _db = db;
        _approval = approval;
        _audit = audit;
    }

    [HttpPost("{id:guid}/approve")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var personId = CurrentPersonId();
        if (personId == Guid.Empty)
        {
            return Unauthorized();
        }

        try
        {
            await _approval.ApproveAsync(id, PersonRole.Coordinator, personId, cancellationToken);
            await _audit.RecordAsync(
                User.Identity?.Name ?? "unknown",
                "Approve",
                "AccessException",
                id.ToString(),
                cancellationToken: cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/reject")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(Guid id, CancellationToken cancellationToken)
    {
        var personId = CurrentPersonId();
        var exception = await _db.AccessExceptions.FindAsync(new object[] { id }, cancellationToken);
        if (exception is null)
        {
            return NotFound();
        }

        if (exception.PersonId == personId)
        {
            return BadRequest(new { error = "A person cannot decide their own exception." });
        }

        if (exception.Status != ExceptionStatus.Requested)
        {
            return BadRequest(new { error = "Only a requested exception can be rejected." });
        }

        exception.Status = ExceptionStatus.Rejected;
        exception.ApprovedBy = personId.ToString();
        await _db.SaveChangesAsync(cancellationToken);
        await _audit.RecordAsync(
            User.Identity?.Name ?? "unknown",
            "Reject",
            "AccessException",
            id.ToString(),
            cancellationToken: cancellationToken);

        return NoContent();
    }

    private Guid CurrentPersonId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }
}
