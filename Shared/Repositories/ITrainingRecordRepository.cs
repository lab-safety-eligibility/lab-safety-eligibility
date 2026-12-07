using Shared.Entities;

namespace Shared.Repositories;

public interface ITrainingRecordRepository
{
    Task<IReadOnlyList<TrainingRecord>> ListForPersonAsync(Guid personId, CancellationToken cancellationToken = default);
}
