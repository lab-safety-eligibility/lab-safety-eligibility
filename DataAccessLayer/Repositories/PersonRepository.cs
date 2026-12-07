using Microsoft.EntityFrameworkCore;
using SharedLibrary.Entities;
using SharedLibrary.Repositories;

namespace DataAccessLayer.Repositories;

public class PersonRepository : IPersonRepository
{
    private readonly LabSafetyDbContext _db;

    public PersonRepository(LabSafetyDbContext db)
    {
        _db = db;
    }

    public Task<Person?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Persons.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Person>> ListAsync(CancellationToken cancellationToken = default)
        => await _db.Persons
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .ToListAsync(cancellationToken);
}
