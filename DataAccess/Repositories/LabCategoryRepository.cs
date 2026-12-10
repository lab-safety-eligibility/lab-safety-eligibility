using Microsoft.EntityFrameworkCore;
using Shared.Entities;
using Shared.Repositories;

namespace DataAccess.Repositories;

public class LabCategoryRepository : ILabCategoryRepository
{
    private readonly LabSafetyDbContext _db;

    public LabCategoryRepository(LabSafetyDbContext db)
    {
        _db = db;
    }

    public Task<LabCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.LabCategories
            .Include(x => x.RequiredTrainings)
            .ThenInclude(x => x.TrainingType)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<LabCategory>> ListAsync(CancellationToken cancellationToken = default)
        => await _db.LabCategories
            .AsNoTracking()
            .Include(x => x.RequiredTrainings)
            .ThenInclude(x => x.TrainingType)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
}
