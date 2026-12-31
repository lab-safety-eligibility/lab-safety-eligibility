using DataAccess.Repositories;
using Shared.Entities;
using Shared.Enums;

namespace Testing;

public class AccessExceptionRepositoryTests
{
    [Fact]
    public async Task AddListAndSave_RoundTripsException()
    {
        await using var testDb = await PostgresTestDb.CreateAsync();
        var person = new Person { FullName = "Deniz Su", Email = "deniz@example.test" };
        var category = new LabCategory { Name = "General Labs" };
        testDb.Db.AddRange(person, category);
        await testDb.Db.SaveChangesAsync();

        var older = new AccessException
        {
            PersonId = person.Id,
            LabCategoryId = category.Id,
            Reason = "Make-up lab",
            RequestedBy = "Deniz",
            StartsOn = new DateOnly(2026, 12, 20),
            EndsOn = new DateOnly(2026, 12, 27),
            CreatedAt = new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero)
        };
        var newer = new AccessException
        {
            PersonId = person.Id,
            LabCategoryId = category.Id,
            Reason = "Equipment access",
            RequestedBy = "Deniz",
            StartsOn = new DateOnly(2026, 12, 22),
            EndsOn = new DateOnly(2026, 12, 24),
            CreatedAt = new DateTimeOffset(2026, 12, 22, 9, 0, 0, TimeSpan.Zero)
        };

        var repository = new AccessExceptionRepository(testDb.Db);
        await repository.AddAsync(older);
        await repository.AddAsync(newer);
        await repository.SaveChangesAsync();

        var list = await repository.ListAsync();
        var byId = await repository.GetByIdAsync(older.Id);

        Assert.Equal(new[] { "Equipment access", "Make-up lab" }, list.Select(x => x.Reason));
        Assert.NotNull(byId);
        Assert.Equal(ExceptionStatus.Requested, byId.Status);

        byId.Status = ExceptionStatus.Approved;
        await repository.SaveChangesAsync();

        testDb.Db.ChangeTracker.Clear();
        var refreshed = await repository.GetByIdAsync(older.Id);
        Assert.Equal(ExceptionStatus.Approved, refreshed!.Status);
    }
}
