using Microsoft.EntityFrameworkCore;
using SharedLibrary.Entities;
using SharedLibrary.Repositories;

namespace DataAccessLayer.Repositories;

public class AuditRepository : IAuditRepository
{
    private readonly LabSafetyDbContext _db;

    public AuditRepository(LabSafetyDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(AuditEntry entry, CancellationToken cancellationToken = default)
    {
        _db.AuditEntries.Add(entry);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditEntry>> ListRecentAsync(int count, CancellationToken cancellationToken = default)
        => await _db.AuditEntries
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
}
