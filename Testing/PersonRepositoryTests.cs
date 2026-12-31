using DataAccess.Repositories;
using Shared.Entities;
using Shared.Enums;

namespace Testing;

public class PersonRepositoryTests
{
    [Fact]
    public async Task ListAsync_OrdersByName_AndGetByIdReturnsPerson()
    {
        await using var testDb = await PostgresTestDb.CreateAsync();
        var zeynep = new Person { FullName = "Zeynep Ak", Email = "zeynep@example.test", Role = PersonRole.Student };
        var ali = new Person { FullName = "Ali Vural", Email = "ali@example.test", Role = PersonRole.Technician };

        testDb.Db.Persons.AddRange(zeynep, ali);
        await testDb.Db.SaveChangesAsync();

        var repository = new PersonRepository(testDb.Db);
        var list = await repository.ListAsync();
        var byId = await repository.GetByIdAsync(ali.Id);

        Assert.Equal(new[] { "Ali Vural", "Zeynep Ak" }, list.Select(x => x.FullName));
        Assert.NotNull(byId);
        Assert.Equal("ali@example.test", byId.Email);
        Assert.Equal(PersonRole.Technician, byId.Role);
    }
}
