using Shared.Entities;

namespace Shared.Repositories;

public interface IAccessExceptionRepository
{
    Task<AccessException?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AccessException>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(AccessException exception, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
