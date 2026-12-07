using SharedLibrary.Entities;

namespace SharedLibrary.Repositories;

public interface ITrainingRecordRepository
{
    Task<IReadOnlyList<TrainingRecord>> ListForPersonAsync(Guid personId, CancellationToken cancellationToken = default);
}
