using DataAccess.Repositories;
using Shared.Entities;

namespace Testing;

public class TrainingRecordRepositoryTests
{
    [Fact]
    public async Task ListForPersonAsync_FiltersSortsAndIncludesTrainingType()
    {
        await using var testDb = await PostgresTestDb.CreateAsync();
        var person = new Person { FullName = "Deniz Su", Email = "deniz@example.test" };
        var other = new Person { FullName = "Ece Taş", Email = "ece@example.test" };
        var safety = new TrainingType { Name = "Lab Safety Basics", ValidityMonths = 12 };
        var waste = new TrainingType { Name = "Chemical Waste Management", ValidityMonths = 12 };

        testDb.Db.AddRange(person, other, safety, waste);
        testDb.Db.TrainingRecords.AddRange(
            new TrainingRecord
            {
                Person = person,
                TrainingType = waste,
                CompletedOn = new DateOnly(2026, 1, 10),
                ExpiresOn = new DateOnly(2027, 1, 10)
            },
            new TrainingRecord
            {
                Person = person,
                TrainingType = safety,
                CompletedOn = new DateOnly(2026, 2, 10),
                ExpiresOn = new DateOnly(2027, 2, 10)
            },
            new TrainingRecord
            {
                Person = other,
                TrainingType = safety,
                CompletedOn = new DateOnly(2026, 3, 10),
                ExpiresOn = new DateOnly(2027, 3, 10)
            });
        await testDb.Db.SaveChangesAsync();

        var repository = new TrainingRecordRepository(testDb.Db);
        var records = await repository.ListForPersonAsync(person.Id);

        Assert.Equal(2, records.Count);
        Assert.Equal("Chemical Waste Management", records[0].TrainingType.Name);
        Assert.Equal("Lab Safety Basics", records[1].TrainingType.Name);
        Assert.All(records, record => Assert.Equal(person.Id, record.PersonId));
    }
}
