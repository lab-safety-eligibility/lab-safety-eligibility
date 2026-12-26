using Shared.Entities;
using Shared.Enums;
using Shared.Repositories;

namespace Business.Services;

public class ExceptionApprovalService
{
    private const int MaxDurationDays = 14;
    private readonly IAccessExceptionRepository _exceptions;

    public ExceptionApprovalService(IAccessExceptionRepository exceptions)
    {
        _exceptions = exceptions;
    }

    public async Task ApproveAsync(
        Guid exceptionId,
        PersonRole approverRole,
        Guid approverPersonId,
        CancellationToken cancellationToken = default)
    {
        var exception = await _exceptions.GetByIdAsync(exceptionId, cancellationToken)
            ?? throw new InvalidOperationException($"Exception {exceptionId} was not found.");

        if (approverRole != PersonRole.Coordinator)
        {
            throw new InvalidOperationException("Only the Coordinator can approve an exception.");
        }

        if (exception.PersonId == approverPersonId)
        {
            throw new InvalidOperationException("A person cannot approve their own exception.");
        }

        if (exception.EndsOn.DayNumber - exception.StartsOn.DayNumber > MaxDurationDays)
        {
            throw new InvalidOperationException($"The exception duration must not exceed {MaxDurationDays} days.");
        }

        exception.Status = ExceptionStatus.Approved;
        exception.ApprovedBy = approverPersonId.ToString();
        await _exceptions.SaveChangesAsync(cancellationToken);
    }
}
