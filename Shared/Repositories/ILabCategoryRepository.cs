using Shared.Entities;

namespace Shared.Repositories;

public interface ILabCategoryRepository
{
    Task<LabCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabCategory>> ListAsync(CancellationToken cancellationToken = default);
}
