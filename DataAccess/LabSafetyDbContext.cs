using Microsoft.EntityFrameworkCore;
using Shared.Entities;

namespace DataAccess;

public class LabSafetyDbContext : DbContext
{
    public LabSafetyDbContext(DbContextOptions<LabSafetyDbContext> options) : base(options)
    {
    }

    public DbSet<Person> Persons => Set<Person>();
    public DbSet<TrainingType> TrainingTypes => Set<TrainingType>();
    public DbSet<TrainingRecord> TrainingRecords => Set<TrainingRecord>();
    public DbSet<LabCategory> LabCategories => Set<LabCategory>();
    public DbSet<Lab> Labs => Set<Lab>();
    public DbSet<LabCategoryTrainingRequirement> LabCategoryTrainingRequirements => Set<LabCategoryTrainingRequirement>();
    public DbSet<AccessException> AccessExceptions => Set<AccessException>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<NotificationRead> NotificationReads => Set<NotificationRead>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<TrainingType>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
        });

        modelBuilder.Entity<TrainingRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.Person)
                .WithMany(x => x.TrainingRecords)
                .HasForeignKey(x => x.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.TrainingType)
                .WithMany(x => x.Records)
                .HasForeignKey(x => x.TrainingTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LabCategory>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
        });

        modelBuilder.Entity<Lab>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.HasOne(x => x.LabCategory)
                .WithMany(x => x.Labs)
                .HasForeignKey(x => x.LabCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LabCategoryTrainingRequirement>(entity =>
        {
            entity.HasKey(x => new { x.LabCategoryId, x.TrainingTypeId });
            entity.HasOne(x => x.LabCategory)
                .WithMany(x => x.RequiredTrainings)
                .HasForeignKey(x => x.LabCategoryId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.TrainingType)
                .WithMany(x => x.CategoryRequirements)
                .HasForeignKey(x => x.TrainingTypeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AccessException>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Reason).HasMaxLength(500).IsRequired();
            entity.Property(x => x.RequestedBy).HasMaxLength(160).IsRequired();
            entity.HasOne(x => x.Person)
                .WithMany()
                .HasForeignKey(x => x.PersonId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.LabCategory)
                .WithMany()
                .HasForeignKey(x => x.LabCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditEntry>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Actor).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Action).HasMaxLength(120).IsRequired();
            entity.Property(x => x.EntityType).HasMaxLength(120).IsRequired();
            entity.Property(x => x.EntityId).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Details).HasMaxLength(1000);
        });

        modelBuilder.Entity<NotificationRead>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Key).HasMaxLength(160).IsRequired();
            entity.HasIndex(x => new { x.PersonId, x.Key }).IsUnique();
            entity.HasOne(x => x.Person)
                .WithMany()
                .HasForeignKey(x => x.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}
