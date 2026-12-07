using SharedLibrary.Entities;

namespace SharedLibrary.Repositories;

public interface IPersonRepository
{
    Task<Person?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Person>> ListAsync(CancellationToken cancellationToken = default);
}
