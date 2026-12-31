using Microsoft.EntityFrameworkCore;
using Shared.Entities;
using Shared.Enums;

namespace DataAccess.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(LabSafetyDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.TrainingTypes.AnyAsync(cancellationToken))
        {
            await EnsureChemistryWasteRequirementAsync(db, cancellationToken);
            await EnsureDemoExceptionAsync(db, cancellationToken);
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var labSafety = new TrainingType { Name = "Lab Safety Basics", ValidityMonths = 12 };
        var chemicalWaste = new TrainingType { Name = "Chemical Waste Management", ValidityMonths = 12 };
        var biosafety = new TrainingType { Name = "Biosafety", ValidityMonths = 12 };
        var fireSafety = new TrainingType { Name = "Fire Safety", ValidityMonths = 24 };

        var general = new LabCategory { Name = "General Labs" };
        var chemistry = new LabCategory { Name = "Chemistry Labs" };
        var biology = new LabCategory { Name = "Biology Labs" };

        var generalLab = new Lab { Name = "General Lab A", LabCategory = general };
        var chemistryLab = new Lab { Name = "Chemistry Lab 1", LabCategory = chemistry };
        var biologyLab = new Lab { Name = "Biology Lab 1", LabCategory = biology };

        var ayse = new Person { FullName = "Ayşe Yılmaz", Email = "ayse.yilmaz@example.test", Role = PersonRole.Student };
        var mehmet = new Person { FullName = "Mehmet Demir", Email = "mehmet.demir@example.test", Role = PersonRole.Researcher };
        var elif = new Person { FullName = "Elif Kaya", Email = "elif.kaya@example.test", Role = PersonRole.Technician };
        var can = new Person { FullName = "Can Aydın", Email = "can.aydin@example.test", Role = PersonRole.Coordinator };

        db.TrainingTypes.AddRange(labSafety, chemicalWaste, biosafety, fireSafety);
        db.LabCategories.AddRange(general, chemistry, biology);
        db.Labs.AddRange(generalLab, chemistryLab, biologyLab);
        db.Persons.AddRange(ayse, mehmet, elif, can);

        db.LabCategoryTrainingRequirements.AddRange(
            new LabCategoryTrainingRequirement { LabCategory = general, TrainingType = labSafety },
            new LabCategoryTrainingRequirement { LabCategory = chemistry, TrainingType = labSafety },
            new LabCategoryTrainingRequirement { LabCategory = chemistry, TrainingType = chemicalWaste },
            new LabCategoryTrainingRequirement { LabCategory = biology, TrainingType = labSafety },
            new LabCategoryTrainingRequirement { LabCategory = biology, TrainingType = biosafety });

        db.TrainingRecords.AddRange(
            new TrainingRecord
            {
                Person = ayse,
                TrainingType = labSafety,
                CompletedOn = today.AddMonths(-2),
                ExpiresOn = today.AddMonths(10)
            },
            new TrainingRecord
            {
                Person = mehmet,
                TrainingType = labSafety,
                CompletedOn = today.AddMonths(-18),
                ExpiresOn = today.AddMonths(-6)
            },
            new TrainingRecord
            {
                Person = elif,
                TrainingType = labSafety,
                CompletedOn = today.AddMonths(-1),
                ExpiresOn = today.AddMonths(11)
            },
            new TrainingRecord
            {
                Person = elif,
                TrainingType = chemicalWaste,
                CompletedOn = today.AddMonths(-1),
                ExpiresOn = today.AddMonths(11)
            },
            new TrainingRecord
            {
                Person = can,
                TrainingType = labSafety,
                CompletedOn = today.AddMonths(-3),
                ExpiresOn = today.AddMonths(9)
            },
            new TrainingRecord
            {
                Person = can,
                TrainingType = chemicalWaste,
                CompletedOn = today.AddMonths(-3),
                ExpiresOn = today.AddMonths(9)
            },
            new TrainingRecord
            {
                Person = can,
                TrainingType = biosafety,
                CompletedOn = today.AddMonths(-3),
                ExpiresOn = today.AddMonths(9)
            },
            new TrainingRecord
            {
                Person = can,
                TrainingType = fireSafety,
                CompletedOn = today.AddMonths(-3),
                ExpiresOn = today.AddMonths(21)
            });

        db.AuditEntries.Add(new AuditEntry
        {
            Actor = "seed",
            Action = "seed",
            EntityType = "Database",
            EntityId = "initial",
            Details = "Initial synthetic training and lab data."
        });

        db.AccessExceptions.Add(new AccessException
        {
            Person = ayse,
            LabCategory = general,
            Reason = "Make-up lab after a schedule conflict",
            RequestedBy = ayse.FullName,
            StartsOn = today,
            EndsOn = today.AddDays(7),
            Status = ExceptionStatus.Requested
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task EnsureDemoExceptionAsync(LabSafetyDbContext db, CancellationToken cancellationToken)
    {
        var ayse = await db.Persons.FirstOrDefaultAsync(x => x.Email == "ayse.yilmaz@example.test", cancellationToken);
        var general = await db.LabCategories.FirstOrDefaultAsync(x => x.Name == "General Labs", cancellationToken);

        if (ayse is null || general is null)
        {
            return;
        }

        if (await db.AccessExceptions.AnyAsync(
            x => x.PersonId == ayse.Id && x.Status == ExceptionStatus.Requested,
            cancellationToken))
        {
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        db.AccessExceptions.Add(new AccessException
        {
            PersonId = ayse.Id,
            LabCategoryId = general.Id,
            Reason = "Make-up lab after a schedule conflict",
            RequestedBy = ayse.FullName,
            StartsOn = today,
            EndsOn = today.AddDays(7),
            Status = ExceptionStatus.Requested
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task EnsureChemistryWasteRequirementAsync(LabSafetyDbContext db, CancellationToken cancellationToken)
    {
        var chemistry = await db.LabCategories
            .Include(x => x.RequiredTrainings)
            .FirstOrDefaultAsync(x => x.Name == "Chemistry Labs", cancellationToken);

        var chemicalWaste = await db.TrainingTypes
            .FirstOrDefaultAsync(x => x.Name == "Chemical Waste Management", cancellationToken);

        if (chemistry is null || chemicalWaste is null)
        {
            return;
        }

        if (chemistry.RequiredTrainings.Any(x => x.TrainingTypeId == chemicalWaste.Id))
        {
            return;
        }

        db.LabCategoryTrainingRequirements.Add(new LabCategoryTrainingRequirement
        {
            LabCategoryId = chemistry.Id,
            TrainingTypeId = chemicalWaste.Id
        });

        await db.SaveChangesAsync(cancellationToken);
    }
}
