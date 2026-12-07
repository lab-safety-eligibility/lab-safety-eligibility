using SharedLibrary.Entities;

namespace SharedLibrary.Repositories;

public interface ILabRepository
{
    Task<Lab?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Lab>> ListAsync(CancellationToken cancellationToken = default);
}
