using Microsoft.EntityFrameworkCore;
using SharedLibrary.Entities;
using SharedLibrary.Repositories;

namespace DataAccessLayer.Repositories;

public class TrainingRecordRepository : ITrainingRecordRepository
{
    private readonly LabSafetyDbContext _db;

    public TrainingRecordRepository(LabSafetyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TrainingRecord>> ListForPersonAsync(Guid personId, CancellationToken cancellationToken = default)
        => await _db.TrainingRecords
            .AsNoTracking()
            .Include(x => x.TrainingType)
            .Where(x => x.PersonId == personId)
            .OrderBy(x => x.ExpiresOn)
            .ToListAsync(cancellationToken);
}
