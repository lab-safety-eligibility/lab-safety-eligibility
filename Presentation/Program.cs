using Business.Services;
using DataAccess;
using DataAccess.Repositories;
using DataAccess.Seed;
using Microsoft.EntityFrameworkCore;
using Shared.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Host=localhost;Port=5432;Database=labsafety;Username=postgres;Password=postgres";

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<LabSafetyDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<ITrainingRecordRepository, TrainingRecordRepository>();
builder.Services.AddScoped<ILabRepository, LabRepository>();
builder.Services.AddScoped<ILabCategoryRepository, LabCategoryRepository>();
builder.Services.AddScoped<IAccessExceptionRepository, AccessExceptionRepository>();
builder.Services.AddScoped<IAuditRepository, AuditRepository>();
builder.Services.AddScoped<IEligibilityService, EligibilityService>();
builder.Services.AddScoped<LabCategoryService>();
builder.Services.AddScoped<TrainingExpiryService>();
builder.Services.AddScoped<ExceptionApprovalService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<TrainingRecordQueryService>();

builder.Services.AddHealthChecks().AddDbContextCheck<LabSafetyDbContext>("database");
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<LabSafetyDbContext>();
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db);
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Database migration or seed was skipped. The database may not be reachable yet.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHealthChecks("/health");

app.Run();
