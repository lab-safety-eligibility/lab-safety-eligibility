using Microsoft.EntityFrameworkCore;
using SharedLibrary.Entities;
using SharedLibrary.Repositories;

namespace DataAccessLayer.Repositories;

public class LabRepository : ILabRepository
{
    private readonly LabSafetyDbContext _db;

    public LabRepository(LabSafetyDbContext db)
    {
        _db = db;
    }

    public Task<Lab?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Labs
            .Include(x => x.LabCategory)
            .ThenInclude(x => x.RequiredTrainings)
            .ThenInclude(x => x.TrainingType)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Lab>> ListAsync(CancellationToken cancellationToken = default)
        => await _db.Labs
            .AsNoTracking()
            .Include(x => x.LabCategory)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
}
