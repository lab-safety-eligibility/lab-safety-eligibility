using Shared.Entities;
using Shared.Repositories;

namespace Business.Services;

public class AuditService
{
    private readonly IAuditRepository _audit;

    public AuditService(IAuditRepository audit)
    {
        _audit = audit;
    }

    public Task RecordAsync(
        string actor,
        string action,
        string entityType,
        string entityId,
        string? details = null,
        CancellationToken cancellationToken = default)
    {
        var entry = new AuditEntry
        {
            Actor = actor,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details
        };

        return _audit.AddAsync(entry, cancellationToken);
    }
}
