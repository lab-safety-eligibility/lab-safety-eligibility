using Microsoft.EntityFrameworkCore;
using Shared.Entities;
using Shared.Repositories;

namespace DataAccess.Repositories;

public class AccessExceptionRepository : IAccessExceptionRepository
{
    private readonly LabSafetyDbContext _db;

    public AccessExceptionRepository(LabSafetyDbContext db)
    {
        _db = db;
    }

    public Task<AccessException?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.AccessExceptions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<AccessException>> ListAsync(CancellationToken cancellationToken = default)
        => await _db.AccessExceptions
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(AccessException exception, CancellationToken cancellationToken = default)
        => await _db.AccessExceptions.AddAsync(exception, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}
