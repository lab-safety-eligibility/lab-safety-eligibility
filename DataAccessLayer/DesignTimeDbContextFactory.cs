using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccessLayer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<LabSafetyDbContext>
{
    public LabSafetyDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<LabSafetyDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=labsafety;Username=postgres;Password=postgres")
            .Options;

        return new LabSafetyDbContext(options);
    }
}
